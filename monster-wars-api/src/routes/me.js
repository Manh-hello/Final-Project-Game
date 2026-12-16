import { Router } from 'express';
import { z } from 'zod';
import { prisma } from '../db.js';
import { asyncHandler } from '../utils/asyncHandler.js';
import { validate } from '../middleware/validate.js';
import { requireAuth } from '../middleware/auth.js';
import { badRequest, notFound } from '../utils/httpError.js';
import { expToNext, rankLabel, MAX_PET_LEVEL } from '../utils/leveling.js';

const router = Router();
router.use(requireAuth);

// Hồ sơ + thông số hiển thị ở MainMenu / ProfileScene
router.get('/', asyncHandler(async (req, res) => {
  const userId = req.user.id;
  const [user, profile, petsOwned, achUnlocked, achTotal, bestMap] = await Promise.all([
    prisma.user.findUnique({ where: { id: userId }, select: { id: true, username: true, email: true, role: true, createdAt: true } }),
    prisma.playerProfile.findUnique({ where: { userId } }),
    prisma.userPet.count({ where: { userId } }),
    prisma.userAchievement.count({ where: { userId, unlockedAt: { not: null } } }),
    prisma.achievement.count(),
    prisma.userMap.findFirst({
      where: { userId, timesWon: { gt: 0 }, bestTimeSec: { not: null } },
      include: { map: { select: { nameVi: true } } },
      orderBy: [{ timesWon: 'desc' }, { bestTimeSec: 'asc' }],
    }),
  ]);
  if (!user || !profile) throw notFound('PROFILE_NOT_FOUND');
  const totalExp = Number(profile.totalExp);
  let level = 1;
  let remainingExp = totalExp;
  while (level < MAX_PET_LEVEL && remainingExp >= expToNext(level)) {
    remainingExp -= expToNext(level);
    level += 1;
  }
  const lastMap = profile.lastMapId
    ? await prisma.gameMap.findUnique({ where: { id: profile.lastMapId }, select: { nameVi: true } })
    : null;
  const profileView = {
    ...profile,
    gold: profile.gold.toString(),
    totalExp: profile.totalExp.toString(),
    level,
    expIntoLevel: remainingExp,
    expToNext: level >= MAX_PET_LEVEL ? 0 : expToNext(level),
    rank: rankLabel(profile.rankPoints),
  };
  res.json({
    user,
    profile: profileView,
    stats: {
      petsOwned,
      achievementsUnlocked: achUnlocked,
      achievementsTotal: achTotal,
      totalKills: profile.totalKills,
      totalWins: profile.totalWins,
      totalMatches: profile.totalMatches,
      totalPlaytimeSec: profile.totalPlaytimeSec,
      bestMapName: bestMap?.map.nameVi ?? 'Chưa có',
      bestTimeSec: bestMap?.bestTimeSec ?? 0,
      currentMapName: lastMap?.nameVi ?? bestMap?.map.nameVi ?? 'Chưa có',
    },
  });
}));

const patchSchema = z.object({
  displayName: z.string().trim().min(1).max(30).optional(),
  musicVolume: z.number().int().min(0).max(100).optional(),
  sfxVolume: z.number().int().min(0).max(100).optional(),
  lastMapId: z.number().int().positive().nullable().optional(),
});

router.patch('/', validate(patchSchema), asyncHandler(async (req, res) => {
  const userId = req.user.id;
  const { lastMapId } = req.body;
  if (lastMapId) {
    const um = await prisma.userMap.findUnique({ where: { userId_mapId: { userId, mapId: lastMapId } } });
    if (!um?.isUnlocked) throw badRequest('MAP_LOCKED', 'Map chưa mở khóa');
  }
  const profile = await prisma.playerProfile.update({ where: { userId }, data: req.body });
  res.json({
    profile: {
      ...profile,
      gold: profile.gold.toString(),
      totalExp: profile.totalExp.toString(),
      rank: rankLabel(profile.rankPoints),
    },
  });
}));

// Lịch sử thu/chi vàng-đá
router.get('/ledger', asyncHandler(async (req, res) => {
  const take = Math.min(Number(req.query.limit) || 50, 200);
  const rows = await prisma.currencyLedger.findMany({
    where: { userId: req.user.id }, orderBy: { id: 'desc' }, take,
  });
  res.json({ ledger: rows });
}));

export default router;
