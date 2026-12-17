import { z } from 'zod';
import { validate } from '../middleware/validate.js';
import { activities,claimActivity,visibleQuest } from '../services/activities.js';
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
  const [quests,activity] = await Promise.all([
    prisma.quest.findMany({ where: { isActive: true }, orderBy: { id: 'asc' }, include: { rewardItem: { select: { code: true, nameVi: true } } } }),
    activities(prisma,userId),
  ]);
  const keys = [...new Set(quests.map((q) => periodKey(q.period)))];
  const rows = await prisma.userQuest.findMany({ where: { userId, periodKey: { in: keys } } });
  const byKey = new Map(rows.map((r) => [`${r.questId}:${r.periodKey}`, r]));

  res.json({
    activity,
    quests: quests.filter(q=>visibleQuest(q.code,activity.day)||byKey.has(q.id+':'+periodKey(q.period))).map((q) => {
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

router.post('/activity',validate(z.object({kind:z.enum(['daily','raid']),key:z.string().max(12)})),asyncHandler(async(req,res)=>{
  res.json(await prisma.$transaction(tx=>claimActivity(tx,req.user.id,req.body.kind,req.body.key)));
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
