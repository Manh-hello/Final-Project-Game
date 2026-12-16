import { conflict } from '../utils/httpError.js';
import { expToNext, MAX_PET_LEVEL } from '../utils/leveling.js';

/**
 * Tặng thú cho người chơi. KHÔNG sở hữu trùng -> 409 DUPLICATE_PET nếu đã có.
 * Tự tạo user_pet_skills (level 1) cho mọi skill của loài đó.
 */
export async function grantPet(tx, userId, petId) {
  const existed = await tx.userPet.findUnique({ where: { userId_petId: { userId, petId } } });
  if (existed) throw conflict('DUPLICATE_PET', 'Bạn đã sở hữu loài thú này');

  const userPet = await tx.userPet.create({ data: { userId, petId } });
  const petSkills = await tx.petSkill.findMany({ where: { petId } });
  if (petSkills.length) {
    await tx.userPetSkill.createMany({
      data: petSkills.map((ps) => ({ userPetId: userPet.id, skillId: ps.skillId, level: 1 })),
    });
  }
  return userPet;
}

/** Cộng EXP cho thú, tự lên cấp. Trả về {level, exp, levelsGained}. */
export async function addPetExp(tx, userPetId, amount) {
  const up = await tx.userPet.findUnique({ where: { id: userPetId }, select: { level: true, exp: true } });
  let { level, exp } = up;
  const startLevel = level;
  exp += Math.max(0, Math.floor(amount));
  while (level < MAX_PET_LEVEL && exp >= expToNext(level)) {
    exp -= expToNext(level);
    level += 1;
  }
  if (level >= MAX_PET_LEVEL) exp = 0;
  await tx.userPet.update({ where: { id: userPetId }, data: { level, exp } });
  return { level, exp, expToNext: level >= MAX_PET_LEVEL ? 0 : expToNext(level), levelsGained: level - startLevel };
}
