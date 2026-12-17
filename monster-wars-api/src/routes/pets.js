import { appearance } from '../services/depth.js';
import { stats } from '../services/fighter.js';
import { bonuses } from '../services/gear.js';
import { Router } from 'express';
import { z } from 'zod';
import { prisma } from '../db.js';
import { asyncHandler } from '../utils/asyncHandler.js';
import { validate } from '../middleware/validate.js';
import { requireAuth } from '../middleware/auth.js';
import { parseBigId, parseIntId } from '../utils/ids.js';
import { badRequest, conflict, notFound } from '../utils/httpError.js';
import { expToNext, MAX_PET_LEVEL, MAX_SKILL_LEVEL } from '../utils/leveling.js';
import { changeCurrency } from '../services/currency.js';
import { removeItem } from '../services/inventory.js';
import { trackQuest } from '../services/quests.js';

const router = Router();
router.use(requireAuth);

// Chi phí nâng cấp skill (chỉnh theo cân bằng game): đá cường hóa = level hiện tại, vàng = 100 * level
const upgradeCost = (level) => ({ stones: level, gold: 100 * level });

function shape(up,bonus) {
  const stage = up.pet.evolutions.find((e) => e.stage === up.evolutionStage);
  const next = up.pet.evolutions.find((e) => e.stage === up.evolutionStage + 1) ?? null;
  const skillLevels = new Map(up.skills.map((s) => [s.skillId, s.level]));

  return {
    id: up.id,
    petId: up.petId,
    code: up.pet.code,
    nameVi: up.pet.nameVi,
    nickname: up.nickname,
    element: up.pet.element,
    rarity: up.pet.rarity,
    level: up.level,
    exp: up.exp,
    expToNext: up.level >= MAX_PET_LEVEL ? 0 : expToNext(up.level),
    evolutionStage: up.evolutionStage,
    stageName: stage?.nameVi ?? null,
    stats: stats(up,bonus),
    nextEvolution: next && up.evolutionStage < up.pet.maxEvolution
      ? { stats:stats({...up,evolutionStage:next.stage},bonus), stage: next.stage, nameVi: next.nameVi, requiredLevel: next.requiredLevel, goldCost: next.goldCost, stoneItemId: next.stoneItemId, stoneQty: next.stoneQty }
      : null,
    skills: up.pet.skills.map((ps) => ({
      skillId: ps.skillId,
      cooldown:Number(ps.skill.cooldown), manaCost:ps.skill.manaCost, speed:Number(ps.skill.speed),
      baseDamage: Math.round(ps.skill.damage*stats(up,bonus).damageMultiplier),
      code: ps.skill.code,
      nameVi: ps.skill.nameVi,
      description: ps.skill.description,
      slotIndex: ps.slotIndex,
      unlocked: up.evolutionStage >= ps.unlockStage,
      unlockStage: ps.unlockStage,
      learned: skillLevels.get(ps.skillId) ?? 1,
      level: Math.min(up.level,skillLevels.get(ps.skillId) ?? 1),
      nextUpgradeCost: (skillLevels.get(ps.skillId) ?? 1) < MAX_SKILL_LEVEL ? upgradeCost(skillLevels.get(ps.skillId) ?? 1) : null,
    })),
    acquiredAt: up.acquiredAt,
  };
}

const petInclude = {
  skills: true,
  pet: { include: { evolutions: true, skills: { include: { skill: true }, orderBy: { slotIndex: 'asc' } } } },
};

async function loadOwned(db, userId, userPetId) {
  const up = await db.userPet.findFirst({ where: { id: userPetId, userId }, include: petInclude });
  if (!up) throw notFound('PET_NOT_FOUND', 'Bạn không sở hữu thú này');
  return up;
}

// "Thú sở hữu: N"
router.get('/', asyncHandler(async (req, res) => {
  const [bonus, list, profile] = await Promise.all([
    bonuses(prisma,req.user.id),
    prisma.userPet.findMany({ where: { userId: req.user.id }, include: petInclude, orderBy: { id: 'asc' } }),
    prisma.playerProfile.findUnique({ where: { userId: req.user.id }, select: { selectedUserPetId:true,skin:true,titleStyle:true,auraStyle:true,totalWins:true } }),
  ]);
  res.json({ appearance:appearance(profile), selectedUserPetId: profile.selectedUserPetId, pets: list.map(up=>shape(up,bonus)) });
}));

router.get('/:id', asyncHandler(async (req, res) => {
  res.json({ pet: shape(await loadOwned(prisma, req.user.id, parseBigId(req.params.id)),await bonuses(prisma,req.user.id)) });
}));

// Chọn thú ở PlayerScene
router.put('/selected', validate(z.object({ userPetId: z.coerce.bigint().positive() })), asyncHandler(async (req, res) => {
  await loadOwned(prisma, req.user.id, req.body.userPetId);
  await prisma.playerProfile.update({ where: { userId: req.user.id }, data: { selectedUserPetId: req.body.userPetId } });
  res.json({ selectedUserPetId: req.body.userPetId });
}));

router.patch('/:id', validate(z.object({ nickname: z.string().trim().min(1).max(30).nullable() })), asyncHandler(async (req, res) => {
  const id = parseBigId(req.params.id);
  await loadOwned(prisma, req.user.id, id);
  await prisma.userPet.update({ where: { id }, data: { nickname: req.body.nickname } });
  res.json({ pet: shape(await loadOwned(prisma, req.user.id, id),await bonuses(prisma,req.user.id)) });
}));

// Nút TIẾN HÓA
router.post('/:id/evolve', asyncHandler(async (req, res) => {
  const userId = req.user.id;
  const id = parseBigId(req.params.id);

  const result = await prisma.$transaction(async (tx) => {
    const up = await loadOwned(tx, userId, id);
    const nextStage = up.evolutionStage + 1;
    const evo = up.pet.evolutions.find((e) => e.stage === nextStage);
    if (!evo || nextStage > up.pet.maxEvolution) throw badRequest('MAX_EVOLUTION', 'Thú đã tiến hóa tối đa');
    if (up.level < evo.requiredLevel) throw badRequest('LEVEL_TOO_LOW', `Cần đạt cấp ${evo.requiredLevel}`);

    // Khóa lạc quan: chỉ tiến hóa nếu stage vẫn như cũ (chống bấm 2 request song song)
    const lock = await tx.userPet.updateMany({ where: { id, userId, evolutionStage: up.evolutionStage }, data: { evolutionStage: nextStage } });
    if (lock.count === 0) throw conflict('CONCURRENT_UPDATE', 'Thao tác bị trùng, thử lại');

    await changeCurrency(tx, userId, 'gold', -evo.goldCost, 'evolve', Number(id));
    if (evo.stoneItemId && evo.stoneQty > 0) await removeItem(tx, userId, evo.stoneItemId, evo.stoneQty);

    await trackQuest(tx, userId, 'evolve_pet', 1, { refId: up.petId });
    return loadOwned(tx, userId, id);
  }, { timeout: 15000 });

  res.json({ pet: shape(result,await bonuses(prisma,req.user.id)) });
}));

// Nâng cấp kỹ năng bằng Đá cường hóa
router.post('/:id/skills/:skillId/upgrade', asyncHandler(async (req, res) => {
  const userId = req.user.id;
  const id = parseBigId(req.params.id);
  const skillId = parseIntId(req.params.skillId, 'skillId');

  const result = await prisma.$transaction(async (tx) => {
    const up = await loadOwned(tx, userId, id);
    const ps = up.pet.skills.find((s) => s.skillId === skillId);
    if (!ps) throw notFound('SKILL_NOT_FOUND', 'Thú này không có kỹ năng đó');
    if (up.evolutionStage < ps.unlockStage) throw badRequest('SKILL_LOCKED', 'Kỹ năng chưa mở khóa');

    const ups = up.skills.find((s) => s.skillId === skillId);
    const level = ups?.level ?? 1;
    if (level >= MAX_SKILL_LEVEL) throw badRequest('MAX_SKILL_LEVEL', 'Kỹ năng đã đạt cấp tối đa');

    if(level>=up.level)throw badRequest('PET_LEVEL','Thú cần đạt cấp '+(level+1)+' trước khi nâng kỹ năng.');
    const stone = await tx.item.findUnique({ where: { code: 'upgrade_stone' } });
    if (!stone) throw badRequest('CONFIG_ERROR', 'Thiếu vật phẩm upgrade_stone');
    const cost = upgradeCost(level);

    const lock = await tx.userPetSkill.updateMany({ where: { userPetId: id, skillId, level }, data: { level: level + 1 } });
    if (lock.count === 0) throw conflict('CONCURRENT_UPDATE', 'Thao tác bị trùng, thử lại');

    await changeCurrency(tx, userId, 'gold', -cost.gold, 'upgrade', Number(id));
    await removeItem(tx, userId, stone.id, cost.stones);
    return loadOwned(tx, userId, id);
  }, { timeout: 15000 });

  res.json({ pet: shape(result,await bonuses(prisma,req.user.id)) });
}));

const style=z.number().int().min(0).max(2);
router.put('/appearance',validate(z.object({skin:style,titleStyle:style,auraStyle:style}).strict()),asyncHandler(async(req,res)=>{
  const where={userId:req.user.id};
  const current=appearance(await prisma.playerProfile.findUniqueOrThrow({where}));
  if(Object.values(req.body).some(v=>v>current.unlocked))throw badRequest('LOCKED','Chưa đủ số trận thắng.');
  res.json(appearance(await prisma.playerProfile.update({where,data:req.body})));
}));
export default router;
