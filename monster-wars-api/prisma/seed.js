// Seed dữ liệu tĩnh (idempotent: chạy nhiều lần không nhân đôi). Giá trị khởi đầu - chỉnh theo cân bằng game.
import { PrismaClient } from '@prisma/client';

const prisma = new PrismaClient();

async function main() {
  // ---- Vật phẩm
  const items = [
    { code: 'health_fruit', nameVi: 'Quả hồi phục', description: 'Hồi máu', category: 'consumable', effectType: 'heal_hp', effectValue: 30, rarity: 'common' },
    { code: 'xp_crystal', nameVi: 'Tinh thể kinh nghiệm', description: 'Tăng kinh nghiệm cho thú', category: 'consumable', effectType: 'grant_exp', effectValue: 50, rarity: 'common' },
    { code: 'starter_charm', nameVi: 'Bùa hộ mệnh', description: 'Trang bị khởi đầu', category: 'equipment', effectType: 'none', effectValue: 0, rarity: 'common' },
    { code: 'upgrade_stone', nameVi: 'Đá cường hóa', description: 'Nâng cấp chỉ số hoặc kỹ năng', category: 'material', effectType: 'upgrade', effectValue: 1, rarity: 'rare' },
    { code: 'evolution_stone', nameVi: 'Đá tiến hóa', description: 'Nguyên liệu tiến hóa thú', category: 'evolution_stone', effectType: 'evolve', effectValue: 1, rarity: 'epic' },
  ];
  for (const it of items) await prisma.item.upsert({ where: { code: it.code }, update: it, create: it });
  const item = Object.fromEntries((await prisma.item.findMany()).map((i) => [i.code, i]));

  // ---- Thú
  const pets = [
    { code: 'Dragon', nameVi: 'Rồng Địa Ngục', element: 'fire', rarity: 'epic', baseHp: 100, baseMana: 100, isStarter: true },
    // Các lựa chọn ở màn đăng ký đều là thú khởi đầu hợp lệ; createPlayer chỉ cấp đúng mã đã chọn.
    { code: 'Wolf', nameVi: 'Sói', element: null, rarity: 'common', baseHp: 100, baseMana: 80, isStarter: true },
    { code: 'CarnivorousPlant', nameVi: 'Hoa ăn thịt', element: 'plant', rarity: 'rare', baseHp: 90, baseMana: 100, isStarter: true },
  ];
  for (const p of pets) await prisma.pet.upsert({ where: { code: p.code }, update: p, create: p });
  const pet = Object.fromEntries((await prisma.pet.findMany()).map((p) => [p.code, p]));

  // ---- Tiến hóa cho cả ba thú khởi đầu
  const evos = [
    { stage: 1, nameVi: 'Tiến hóa 1', statMultiplier: 1.0, requiredLevel: 1, goldCost: 0, stoneQty: 0 },
    { stage: 2, nameVi: 'Tiến hóa 2', statMultiplier: 1.25, requiredLevel: 10, goldCost: 1000, stoneQty: 3 },
    { stage: 3, nameVi: 'Tiến hóa 3', statMultiplier: 1.6, requiredLevel: 25, goldCost: 5000, stoneQty: 10 },
  ];
  for (const starter of Object.values(pet)) for (const e of evos) {
    const data = { ...e, stoneItemId: item.evolution_stone.id };
    await prisma.petEvolution.upsert({
      where: { petId_stage: { petId: starter.id, stage: e.stage } },
      update: data, create: { petId: starter.id, ...data },
    });
  }

  // ---- Kỹ năng: mỗi thú khởi đầu có ít nhất một kỹ năng hiển thị trong PlayerScene
  const starterSkills = [
    { petCode: 'Dragon', code: 'fire_ball', nameVi: 'Hỏa Cầu', description: 'Bắn quả cầu lửa về phía trước', damage: 10, manaCost: 10, cooldown: 2.0, speed: 8.0, lifeTime: 1.0, effectPrefab: 'dragon_nor' },
    { petCode: 'Wolf', code: 'wind_slash', nameVi: 'Phong Trảm', description: 'Lao tới và chém mục tiêu bằng luồng gió', damage: 9, manaCost: 8, cooldown: 1.6, speed: 10.0, lifeTime: 0.8, effectPrefab: 'wolf_slash' },
    { petCode: 'CarnivorousPlant', code: 'thorn_vine', nameVi: 'Dây Gai', description: 'Phóng dây leo gai làm chậm mục tiêu', damage: 8, manaCost: 12, cooldown: 2.2, speed: 7.0, lifeTime: 1.2, effectPrefab: 'plant_vine' },
  ];
  for (const { petCode, ...definition } of starterSkills) {
    const skill = await prisma.skill.upsert({ where: { code: definition.code }, update: definition, create: definition });
    await prisma.petSkill.upsert({
      where: { petId_skillId: { petId: pet[petCode].id, skillId: skill.id } },
      update: { slotIndex: 0, unlockStage: 1 },
      create: { petId: pet[petCode].id, skillId: skill.id, slotIndex: 0, unlockStage: 1 },
    });
  }

  // ---- Map (chuỗi mở khóa 1 -> 2 -> 3)
  const mapDefs = [
    { code: 'GamePlayMap1', loadingScene: 'LoadingMap1Scene', nameVi: 'Rừng nguyên sinh', biome: 'forest', dangerLevel: 1, recommendedLevel: 1, rewardGold: 100, rewardExp: 50, sortOrder: 1 },
    { code: 'GamePlayMap2', loadingScene: null, nameVi: 'Sa mạc tử địa', biome: 'desert', dangerLevel: 3, recommendedLevel: 10, rewardGold: 250, rewardExp: 120, sortOrder: 2 },
    { code: 'GamePlayMap3', loadingScene: null, nameVi: 'Băng nguyên', biome: 'snow', dangerLevel: 4, recommendedLevel: 20, rewardGold: 500, rewardExp: 250, sortOrder: 3 },
  ];
  const maps = [];
  for (const [i, m] of mapDefs.entries()) {
    const data = { ...m, unlockMapId: i === 0 ? null : maps[i - 1].id };
    maps.push(await prisma.gameMap.upsert({ where: { code: m.code }, update: data, create: data }));
  }

  // ---- Quái + spawn + drop
  const slime = { code: 'Slime', nameVi: 'Slime', maxHp: 100, attackDamage: 10, attackCooldown: 1.0, patrolSpeed: 1.5, chaseSpeed: 3.0, detectRange: 6.0, expReward: 5, goldReward: 2 };
  const mon = await prisma.monster.upsert({ where: { code: slime.code }, update: slime, create: slime });
  for (const m of maps) {
    const data = { totalToSpawn: 10, maxAlive: 4, spawnInterval: 2.0 };
    await prisma.mapMonster.upsert({
      where: { mapId_monsterId: { mapId: m.id, monsterId: mon.id } },
      update: data, create: { mapId: m.id, monsterId: mon.id, ...data },
    });
  }
  const drops = { xp_crystal: 0.3, health_fruit: 0.2, upgrade_stone: 0.05, evolution_stone: 0.02 };
  for (const [code, rate] of Object.entries(drops)) {
    await prisma.monsterDrop.upsert({
      where: { monsterId_itemId: { monsterId: mon.id, itemId: item[code].id } },
      update: { dropRate: rate },
      create: { monsterId: mon.id, itemId: item[code].id, dropRate: rate, minQty: 1, maxQty: 1 },
    });
  }

  // ---- Nhiệm vụ
  const quests = [
    { code: 'welcome_first_crystal', title: 'Tinh thể đầu tiên', description: 'Nhận tinh thể kinh nghiệm khởi đầu', period: 'once', objective: 'collect_item', objectiveRefId: item.xp_crystal.id, targetValue: 1, rewardGold: 100, rewardGems: 2 },
    { code: 'daily_kill_10', title: 'Săn quái', description: 'Hạ 10 quái bất kỳ', period: 'daily', objective: 'kill_monsters', targetValue: 10, rewardGold: 500, rewardGems: 10 },
    { code: 'daily_win_3', title: 'Chiến thắng', description: 'Thắng 3 trận bất kỳ', period: 'daily', objective: 'win_matches', targetValue: 3, rewardGold: 300, rewardGems: 5 },
    { code: 'daily_play_1', title: 'Vào trận', description: 'Hoàn thành một trận đấu', period: 'daily', objective: 'play_matches', targetValue: 1, rewardGold: 150, rewardGems: 2 },
    { code: 'weekly_evolve_1', title: 'Bước tiến hóa', description: 'Tiến hóa một thú bất kỳ', period: 'weekly', objective: 'evolve_pet', targetValue: 1, rewardGold: 500, rewardGems: 8 },
  ];
  for (const q of quests) await prisma.quest.upsert({ where: { code: q.code }, update: q, create: q });

  // ---- Thành tựu
  const achs = [
    { code: 'first_pet', nameVi: 'Người đồng hành', description: 'Sở hữu thú đầu tiên', metric: 'pets_owned', targetValue: 1, rewardGold: 100, rewardGems: 2, sortOrder: 1 },
    { code: 'kill_100', nameVi: 'Thợ săn tập sự', description: 'Hạ tổng cộng 100 quái', metric: 'total_kills', targetValue: 100, rewardGold: 500, rewardGems: 10, sortOrder: 2 },
    { code: 'win_10', nameVi: 'Chiến binh', description: 'Thắng 10 trận', metric: 'total_wins', targetValue: 10, rewardGold: 500, rewardGems: 10, sortOrder: 3 },
    { code: 'pets_5', nameVi: 'Nhà sưu tầm', description: 'Sở hữu 5 thú khác nhau', metric: 'pets_owned', targetValue: 5, rewardGold: 1000, rewardGems: 20, sortOrder: 4 },
    { code: 'matches_10', nameVi: 'Tân binh bền bỉ', description: 'Hoàn thành 10 trận', metric: 'total_matches', targetValue: 10, rewardGold: 600, rewardGems: 10, sortOrder: 5 },
    { code: 'maps_1', nameVi: 'Chinh phục vùng đất', description: 'Hoàn thành bản đồ đầu tiên', metric: 'maps_cleared', targetValue: 1, rewardGold: 400, rewardGems: 8, sortOrder: 6 },
  ];
  for (const a of achs) await prisma.achievement.upsert({ where: { code: a.code }, update: a, create: a });

  console.log('Seed xong.');
}

main().catch((e) => { console.error(e); process.exit(1); }).finally(() => prisma.$disconnect());
