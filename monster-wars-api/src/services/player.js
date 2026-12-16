import { grantPet } from './pets.js';
import { syncAchievements } from './achievements.js';
import { addItem } from './inventory.js';
import { trackQuest } from './quests.js';

/** Tạo tài khoản đầy đủ: user + hồ sơ + thú khởi đầu + mở map đầu tiên. */
export async function createPlayer(tx, { username, email, passwordHash, displayName, starterPetCode }) {
  const user = await tx.user.create({ data: { username, email, passwordHash } });
  await tx.playerProfile.create({ data: { userId: user.id, displayName: displayName || username } });

  const starter = starterPetCode
    ? await tx.pet.findFirst({ where: { code: starterPetCode, isStarter: true, isActive: true } })
    : await tx.pet.findFirst({ where: { isStarter: true, isActive: true }, orderBy: { id: 'asc' } });
  if (starter) {
    const ownedPet = await grantPet(tx, user.id, starter.id);
    await tx.playerProfile.update({ where: { userId: user.id }, data: { selectedUserPetId: ownedPet.id } });
  }

  // Bộ đồ cơ bản giúp inventory và luồng dùng XP hiển thị ngay sau đăng ký.
  const starterItems = await tx.item.findMany({ where: { code: { in: ['xp_crystal', 'health_fruit', 'starter_charm', 'upgrade_stone', 'evolution_stone'] }, isActive: true } });
  for (const item of starterItems) {
    const quantity = item.code === 'xp_crystal' ? 3 : item.code === 'starter_charm' ? 1 : 2;
    await addItem(tx, user.id, item.id, quantity);
    if (item.code === 'xp_crystal') await trackQuest(tx, user.id, 'collect_item', quantity, { refId: item.id });
  }

  const openMaps = await tx.gameMap.findMany({ where: { isActive: true, unlockMapId: null } });
  if (openMaps.length) {
    await tx.userMap.createMany({ data: openMaps.map((m) => ({ userId: user.id, mapId: m.id, isUnlocked: true })) });
  }
  await syncAchievements(tx, user.id);
  return user;
}
