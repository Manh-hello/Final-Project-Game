import { Router } from 'express';
import { prisma } from '../db.js';
import { asyncHandler } from '../utils/asyncHandler.js';
import { requireAuth } from '../middleware/auth.js';
import { parseIntId } from '../utils/ids.js';
import { conflict, notFound } from '../utils/httpError.js';
import { periodKey } from '../utils/period.js';
import { grantReward } from '../services/quests.js';

const router = Router();
router.use(requireAuth);

// Danh sách nhiệm vụ + tiến độ của kỳ hiện tại ("3 / 10")
router.get('/', asyncHandler(async (req, res) => {
  const userId = req.user.id;
  const quests = await prisma.quest.findMany({ where: { isActive: true }, orderBy: { id: 'asc' }, include: { rewardItem: { select: { code: true, nameVi: true } } } });
  const keys = [...new Set(quests.map((q) => periodKey(q.period)))];
  const rows = await prisma.userQuest.findMany({ where: { userId, periodKey: { in: keys } } });
  const byKey = new Map(rows.map((r) => [`${r.questId}:${r.periodKey}`, r]));

  res.json({
    quests: quests.map((q) => {
      const key = periodKey(q.period);
      const r = byKey.get(`${q.id}:${key}`);
      return {
        id: q.id, code: q.code, title: q.title, description: q.description, period: q.period,
        periodKey: key,
        progress: r?.progress ?? 0,
        target: q.targetValue,
        status: r?.status ?? 'in_progress',
        reward: { gold: q.rewardGold, gems: q.rewardGems, exp: q.rewardExp, item: q.rewardItem, itemQty: q.rewardItemQty },
      };
    }),
  });
}));

// Nhận thưởng
router.post('/:id/claim', asyncHandler(async (req, res) => {
  const userId = req.user.id;
  const questId = parseIntId(req.params.id);

  await prisma.$transaction(async (tx) => {
    const q = await tx.quest.findFirst({ where: { id: questId, isActive: true } });
    if (!q) throw notFound('QUEST_NOT_FOUND', 'Nhiệm vụ không tồn tại');
    const key = periodKey(q.period);
    // chuyển completed -> claimed nguyên tử: chỉ 1 request thắng
    const r = await tx.userQuest.updateMany({
      where: { userId, questId, periodKey: key, status: 'completed' },
      data: { status: 'claimed', claimedAt: new Date() },
    });
    if (r.count === 0) throw conflict('NOT_CLAIMABLE', 'Nhiệm vụ chưa hoàn thành hoặc đã nhận thưởng');
    await grantReward(tx, userId, q, 'quest', questId);
  });
  res.json({ claimed: true });
}));

export default router;
