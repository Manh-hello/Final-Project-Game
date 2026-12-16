import { Router } from 'express';
import { prisma } from '../db.js';
import { asyncHandler } from '../utils/asyncHandler.js';
import { requireAuth } from '../middleware/auth.js';

const router = Router();
router.use(requireAuth);

// Sổ quái: quái chưa từng hạ chỉ lộ tên/ẩn chỉ số
router.get('/', asyncHandler(async (req, res) => {
  const [monsters, mine] = await Promise.all([
    prisma.monster.findMany({
      where: { isActive: true }, orderBy: { id: 'asc' },
      include: { drops: { include: { item: { select: { code: true, nameVi: true } } } }, mapMonsters: { include: { map: { select: { id: true, nameVi: true } } } } },
    }),
    prisma.userMonsterKill.findMany({ where: { userId: req.user.id } }),
  ]);
  const byId = new Map(mine.map((m) => [m.monsterId, m]));
  res.json({
    discovered: mine.filter((m) => m.kills > 0).length,
    total: monsters.length,
    monsters: monsters.map((m) => {
      const k = byId.get(m.id);
      const found = (k?.kills ?? 0) > 0;
      if (!found) return { id: m.id, code: m.code, discovered: false, kills: 0 };
      return {
        id: m.id, code: m.code, nameVi: m.nameVi, discovered: true, kills: k.kills, firstKilledAt: k.firstKilledAt,
        stats: { maxHp: m.maxHp, attackDamage: m.attackDamage, expReward: m.expReward, goldReward: m.goldReward },
        drops: m.drops.map((d) => ({ ...d.item, dropRate: Number(d.dropRate) })),
        maps: m.mapMonsters.map((mm) => mm.map),
      };
    }),
  });
}));

export default router;
