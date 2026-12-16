import { Router } from 'express';
import { prisma } from '../db.js';
import { asyncHandler } from '../utils/asyncHandler.js';
import { requireAuth } from '../middleware/auth.js';
import { parseIntId } from '../utils/ids.js';
import { conflict, notFound } from '../utils/httpError.js';
import { grantReward } from '../services/quests.js';
import { syncAchievements } from '../services/achievements.js';

const router = Router();
router.use(requireAuth);

// "Thành tựu: 8 / 40"
router.get('/', asyncHandler(async (req, res) => {
  const userId = req.user.id;
  await prisma.$transaction((tx) => syncAchievements(tx, userId)); // đảm bảo số liệu mới nhất
  const [all, mine] = await Promise.all([
    prisma.achievement.findMany({ orderBy: { sortOrder: 'asc' }, include: { rewardItem: { select: { code: true, nameVi: true } } } }),
    prisma.userAchievement.findMany({ where: { userId } }),
  ]);
  const byId = new Map(mine.map((m) => [m.achievementId, m]));
  const list = all.map((a) => {
    const m = byId.get(a.id);
    return {
      id: a.id, code: a.code, nameVi: a.nameVi, description: a.description, metric: a.metric,
      progress: m?.progress ?? 0, target: a.targetValue,
      unlocked: !!m?.unlockedAt, claimed: !!m?.claimedAt,
      reward: { gold: a.rewardGold, gems: a.rewardGems, item: a.rewardItem, itemQty: a.rewardItemQty },
    };
  });
  res.json({ unlocked: list.filter((a) => a.unlocked).length, total: list.length, achievements: list });
}));

router.post('/:id/claim', asyncHandler(async (req, res) => {
  const userId = req.user.id;
  const id = parseIntId(req.params.id);
  await prisma.$transaction(async (tx) => {
    const a = await tx.achievement.findUnique({ where: { id } });
    if (!a) throw notFound('ACHIEVEMENT_NOT_FOUND', 'Thành tựu không tồn tại');
    const r = await tx.userAchievement.updateMany({
      where: { userId, achievementId: id, unlockedAt: { not: null }, claimedAt: null },
      data: { claimedAt: new Date() },
    });
    if (r.count === 0) throw conflict('NOT_CLAIMABLE', 'Thành tựu chưa mở khóa hoặc đã nhận thưởng');
    await grantReward(tx, userId, a, 'achievement', id);
  });
  res.json({ claimed: true });
}));

export default router;
