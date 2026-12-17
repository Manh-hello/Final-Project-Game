import { conflict } from '../utils/httpError.js';
import { visibleQuest } from './activities.js';
import { periodKey } from '../utils/period.js';
import { changeCurrency } from './currency.js';
import { addItem } from './inventory.js';

/**
 * Ghi nhận tiến độ nhiệm vụ.
 *  - amount: lượng cộng thêm (hoặc giá trị tuyệt đối nếu absolute=true, vd reach_level)
 *  - refId : item_id / monster_id / map_id nếu nhiệm vụ gắn riêng (objective_ref_id)
 */
export async function trackQuest(tx, userId, objective, amount, { refId = null, absolute = false } = {}) {
  if (!absolute && amount <= 0) return;
  const refFilter = refId == null ? { objectiveRefId: null } : { OR: [{ objectiveRefId: null }, { objectiveRefId: refId }] };
  const quests = await tx.quest.findMany({ where: { isActive: true, objective, ...refFilter } });

  for (const q of quests) {
    const key = periodKey(q.period);
    const where = { userId_questId_periodKey: { userId, questId: q.id, periodKey: key } };
    const row = await tx.userQuest.findUnique({ where });
    if (!row && !visibleQuest(q.code))continue;
    if (!row) {
      const progress = Math.min(amount, q.targetValue);
      await tx.userQuest.create({
        data: { userId, questId: q.id, periodKey: key, progress, status: progress >= q.targetValue ? 'completed' : 'in_progress' },
      });
    } else if (row.status === 'in_progress') {
      const next = Math.min(absolute ? Math.max(row.progress, amount) : row.progress + amount, q.targetValue);
      await tx.userQuest.update({
        where,
        data: { progress: next, status: next >= q.targetValue ? 'completed' : 'in_progress' },
      });
    }
  }
}

/** Phát thưởng (dùng chung cho nhiệm vụ & thành tựu). */
export async function grantReward(tx, userId, r, reason, refId) {
  await changeCurrency(tx, userId, 'gold', r.rewardGold ?? 0, reason, refId);
  await changeCurrency(tx, userId, 'gems', r.rewardGems ?? 0, reason, refId);
  if (r.rewardExp) {
    await tx.playerProfile.update({ where: { userId }, data: { totalExp: { increment: BigInt(r.rewardExp) } } });
  }
  if (r.rewardItemId && r.rewardItemQty > 0 && await addItem(tx,userId,r.rewardItemId,r.rewardItemQty)!==r.rewardItemQty)
    throw conflict('FULL','Hãy dành đủ chỗ trong túi rồi nhận lại.');
}
