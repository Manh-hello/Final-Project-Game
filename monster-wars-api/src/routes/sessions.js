import { modes,enemyStats } from '../services/depth.js';
import { gear } from '../services/gear.js';
import { fighter } from '../services/fighter.js';
import { Router } from 'express';
import { z } from 'zod';
import { prisma } from '../db.js';
import { config } from '../config.js';
import { asyncHandler } from '../utils/asyncHandler.js';
import { validate } from '../middleware/validate.js';
import { requireAuth } from '../middleware/auth.js';
import { parseBigId } from '../utils/ids.js';
import { badRequest, conflict, notFound } from '../utils/httpError.js';
import { changeCurrency } from '../services/currency.js';
import { addItem } from '../services/inventory.js';
import { addPetExp, grantPet } from '../services/pets.js';
import { trackQuest } from '../services/quests.js';
import { syncAchievements } from '../services/achievements.js';

const router = Router();
router.use(requireAuth);

// ---------------------------------------------------------------------
//  Bấm "Enter" ở MainMenu -> tạo ván (status = playing)
// ---------------------------------------------------------------------
const startSchema = z.object({
  difficulty:z.number().int().min(0).max(2).default(0),
  mapId: z.number().int().positive(),
  userPetId: z.coerce.bigint().positive().optional(), // bỏ trống = thú đang chọn
});

router.post('/start', validate(startSchema), asyncHandler(async (req, res) => {
  const userId = req.user.id;

  const out = await prisma.$transaction(async (tx) => {
    const map = await tx.gameMap.findFirst({ where: { id: req.body.mapId, isActive: true } });
    if (!map) throw notFound('MAP_NOT_FOUND', 'Map không tồn tại');

    const um = await tx.userMap.findUnique({ where: { userId_mapId: { userId, mapId: map.id } } });
    if (!um?.isUnlocked) throw badRequest('MAP_LOCKED', 'Map chưa mở khóa');

    let userPetId = req.body.userPetId;
    if (!userPetId) {
      const p = await tx.playerProfile.findUnique({ where: { userId }, select: { selectedUserPetId: true } });
      userPetId = p.selectedUserPetId;
    }
    if (!userPetId) throw badRequest('NO_PET_SELECTED', 'Chưa chọn thú');
    const pet = await tx.userPet.findFirst({ where: { id: userPetId, userId }, include: {
      skills: true, pet: { include: { evolutions: true, skills: { include: { skill: true }, orderBy: { slotIndex: 'asc' } } } }
    } });
    if (!pet) throw notFound('PET_NOT_FOUND', 'Bạn không sở hữu thú này');

    // Ván cũ bị bỏ dở -> đánh dấu abandoned (không thưởng)
    await tx.gameSession.updateMany({
      where: { userId, status: 'playing' },
      data: { status: 'abandoned', endedAt: new Date() },
    });

    const session = await tx.gameSession.create({ data: { userId, mapId: map.id, userPetId, difficulty:req.body.difficulty } });
    await tx.userMap.update({ where: { userId_mapId: { userId, mapId: map.id } }, data: { timesPlayed: { increment: 1 } } });
    await tx.playerProfile.update({ where: { userId }, data: { lastMapId: map.id, selectedUserPetId: userPetId } });

    const spawns = await tx.mapMonster.findMany({ where: { mapId: map.id }, include: { monster: true } });
    return {
      sessionId: session.id,
      map: { id: map.id, code: map.code, loadingScene: map.loadingScene },
      pet: await fighter(tx,pet),
      spawns: spawns.map((s) => ({
        monsterCode: s.monster.code, nameVi: s.monster.nameVi, totalToSpawn: s.totalToSpawn, maxAlive: s.maxAlive,
        spawnInterval: s.spawnInterval, ...enemyStats(s.monster,pet.pet.element,req.body.difficulty),
      })),
    };
  });
  res.status(201).json(out);
}));

// ---------------------------------------------------------------------
//  GameManager.Win()/GameOver() -> kết thúc ván, tính thưởng PHÍA SERVER
//  Client chỉ báo kết quả + số quái đã hạ theo từng loại.
//  Thời gian lấy theo đồng hồ server (không tin client) để bảng xếp hạng đáng tin.
// ---------------------------------------------------------------------
const finishSchema = z.object({
  result: z.enum(['win', 'lose']),
  kills: z.record(z.string().max(50), z.number().int().min(0).max(10000)).default({}), // { "Slime": 10 }
});

router.post('/:id/finish', validate(finishSchema), asyncHandler(async (req, res) => {
  const userId = req.user.id;
  const sessionId = parseBigId(req.params.id, 'sessionId');
  const { result, kills } = req.body;
  const win = result === 'win';

  const summary = await prisma.$transaction(async (tx) => {
    await tx.$queryRaw`SELECT id FROM users WHERE id=${userId} FOR UPDATE`;
    const s = await tx.gameSession.findFirst({
      where: { id: sessionId, userId },
      include: { map: { include: { mapMonsters: { include: { monster: { include: { drops: true } } } } } } },
    });
    if (!s) throw notFound('SESSION_NOT_FOUND', 'Không tìm thấy ván chơi');
    if (s.status !== 'playing') throw conflict('SESSION_ENDED', 'Ván chơi đã kết thúc');

    // --- kiểm tra số quái báo về có hợp lệ với map không
    const spawnByCode = new Map(s.map.mapMonsters.map((mm) => [mm.monster.code, mm]));
    let totalKills = 0;
    for (const [code, n] of Object.entries(kills)) {
      const mm = spawnByCode.get(code);
      if (!mm) throw badRequest('INVALID_KILLS', `Quái "${code}" không có trong map này`);
      if (n > mm.totalToSpawn) throw badRequest('INVALID_KILLS', `Số quái "${code}" vượt quá số lượng spawn`);
      totalKills += n;
    }
    if (win && config.requireFullClear) {
      for (const mm of spawnByCode.values()) {
        if ((kills[mm.monster.code] ?? 0) < mm.totalToSpawn) {
          throw badRequest('INVALID_RESULT', 'Chưa hạ đủ quái để thắng');
        }
      }
    }

    // --- thời gian theo server
    const now = new Date();
    const durationSec = Math.max(1, Math.round((now - s.startedAt) / 1000));

    // --- thưởng
    let exp = 0;
    let gold = 0;
    const dropMap = new Map(); // itemId -> qty
    const monsterKills = [];
    for (const [code, n] of Object.entries(kills)) {
      if (n === 0) continue;
      const { monster } = spawnByCode.get(code);
      exp += monster.expReward * n;
      gold += monster.goldReward * n;
      monsterKills.push({ monsterId: monster.id, n });
      for (let i = 0; i < n; i++) {
        for (const d of monster.drops) {
          if (Math.random() < Number(d.dropRate)) {
            const q = d.minQty + Math.floor(Math.random() * (d.maxQty - d.minQty + 1));
            dropMap.set(d.itemId, (dropMap.get(d.itemId) ?? 0) + q);
          }
        }
      }
    }
    if(win){exp+=s.map.rewardExp;gold+=s.map.rewardGold;}
    exp=Math.round(exp*modes[s.difficulty].reward);
    gold=Math.round(gold*modes[s.difficulty].reward);
    if (win) {
      const progress=await tx.userMap.findUnique({where:{userId_mapId:{userId,mapId:s.mapId}}});
      if(!progress.firstClearedAt) exp+=s.map.sortOrder*150;
    }

    // --- chốt ván (điều kiện status=playing chống kết thúc 2 lần song song)
    const closed = await tx.gameSession.updateMany({
      where: { id: sessionId, status: 'playing' },
      data: { status: result, kills: totalKills, expGained: exp, goldGained: gold, durationSec, endedAt: now },
    });
    if (closed.count === 0) throw conflict('SESSION_ENDED', 'Ván chơi đã kết thúc');

    // --- vật phẩm rơi
    const drops = [];
    if (dropMap.size) {
      const items = await tx.item.findMany({ where: { id: { in: [...dropMap.keys()] } }, select: { id: true, code: true, nameVi: true } });
      for (const it of items) {
        if(gear[it.code] && await tx.userItem.findFirst({where:{userId,itemId:it.id,quantity:{gt:0}}})) continue;
        const qty = await addItem(tx,userId,it.id,dropMap.get(it.id));
        if(!qty)continue;
        await tx.gameSessionDrop.create({ data: { sessionId, itemId: it.id, quantity: qty } });
        await trackQuest(tx, userId, 'collect_item', qty, { refId: it.id });
        drops.push({ itemId: it.id, code: it.code, nameVi: it.nameVi, quantity: qty });
      }
    }

    // --- tiền, EXP, thống kê hồ sơ
    await changeCurrency(tx, userId, 'gold', gold, 'match_reward', sessionId);
    const pet = await addPetExp(tx, s.userPetId, exp);
    await tx.playerProfile.update({
      where: { userId },
      data: {
        totalMatches: { increment: 1 },
        totalWins: { increment: win ? 1 : 0 },
        totalKills: { increment: totalKills },
        totalPlaytimeSec: { increment: durationSec },
        totalExp: { increment: BigInt(exp) },
        rankPoints: { increment: win ? config.rankPointsWin : 0 },
      },
    });

    // --- sổ quái
    for (const { monsterId, n } of monsterKills) {
      await tx.userMonsterKill.upsert({
        where: { userId_monsterId: { userId, monsterId } },
        create: { userId, monsterId, kills: n, firstKilledAt: now },
        update: { kills: { increment: n } },
      });
      await tx.userMonsterKill.updateMany({ where: { userId, monsterId, firstKilledAt: null }, data: { firstKilledAt: now } });
    }

    // --- tiến trình map + mở map kế tiếp
    const unlockedMaps = [];
    let newPet = null;
    if (win && ['GamePlayMap1','GamePlayMap2'].includes(s.map.code)) {
      const candidates = await tx.pet.findMany({where:{isStarter:true,isActive:true},orderBy:{id:'asc'}});
      const owned = await tx.userPet.findMany({where:{userId}});
      const next = candidates.find(p => !owned.some(o => o.petId === p.id));
      if(next && owned.filter(o=>candidates.some(c=>c.id===o.petId)).length < (s.map.code === 'GamePlayMap1' ? 2 : 3)) {
        await grantPet(tx,userId,next.id);
        newPet = next.nameVi;
      }
    }
    if(win && s.map.code==='GamePlayMap3'){
      const cub=await tx.pet.findUnique({where:{code:'FrostCub'}});
      if(cub?.isActive&&!await tx.userPet.findUnique({where:{userId_petId:{userId,petId:cub.id}}})){
        await grantPet(tx,userId,cub.id);newPet=cub.nameVi;
      }
    }
    if (win) {
      const um = await tx.userMap.findUnique({ where: { userId_mapId: { userId, mapId: s.mapId } } });
      await tx.userMap.update({
        where: { userId_mapId: { userId, mapId: s.mapId } },
        data: {
          timesWon: { increment: 1 },
          bestTimeSec: um.bestTimeSec == null ? durationSec : Math.min(um.bestTimeSec, durationSec),
          firstClearedAt: um.firstClearedAt ?? now,
        },
      });
      const next = await tx.gameMap.findMany({ where: { unlockMapId: s.mapId, isActive: true } });
      for (const m of next) {
        const existing = await tx.userMap.findUnique({ where: { userId_mapId: { userId, mapId: m.id } } });
        if (!existing) {
          await tx.userMap.create({ data: { userId, mapId: m.id, isUnlocked: true } });
          unlockedMaps.push({ id: m.id, code: m.code, nameVi: m.nameVi });
        } else if (!existing.isUnlocked) {
          await tx.userMap.update({ where: { userId_mapId: { userId, mapId: m.id } }, data: { isUnlocked: true } });
          unlockedMaps.push({ id: m.id, code: m.code, nameVi: m.nameVi });
        }
      }
    }

    // --- nhiệm vụ & thành tựu
    await trackQuest(tx, userId, 'play_matches', 1, { refId: s.mapId });
    if (win) await trackQuest(tx, userId, 'win_matches', 1, { refId: s.mapId });
    for (const { monsterId, n } of monsterKills) await trackQuest(tx, userId, 'kill_monsters', n, { refId: monsterId });
    await trackQuest(tx, userId, 'reach_level', pet.level, { absolute: true });
    const newAchievements = await syncAchievements(tx, userId);

    return {
      session: { id: sessionId, status: result, kills: totalKills, durationSec, expGained: exp, goldGained: gold },
      drops,
      pet: { userPetId: s.userPetId, ...pet },
      unlockedMaps,
      newPet, newAchievements,
    };
  }, { timeout: 20000 });

  res.json(summary);
}));

// Lịch sử ván chơi
router.get('/', asyncHandler(async (req, res) => {
  const take = Math.min(Number(req.query.limit) || 20, 100);
  const rows = await prisma.gameSession.findMany({
    where: { userId: req.user.id },
    orderBy: { id: 'desc' },
    take,
    include: { map: { select: { code: true, nameVi: true } }, drops: { include: { item: { select: { code: true, nameVi: true } } } } },
  });
  res.json({ sessions: rows });
}));

export default router;
