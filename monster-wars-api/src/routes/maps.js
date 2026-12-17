import { Router } from 'express';
import { prisma } from '../db.js';
import { asyncHandler } from '../utils/asyncHandler.js';
import { requireAuth } from '../middleware/auth.js';
import { parseIntId } from '../utils/ids.js';
import { notFound } from '../utils/httpError.js';

const router = Router();
router.use(requireAuth);

// Danh sách map + tiến trình của người chơi (MainMenu: khóa/mở, kỷ lục, quái xuất hiện)
router.get('/', asyncHandler(async (req, res) => {
  const userId = req.user.id;
  const [maps, mine] = await Promise.all([
    prisma.gameMap.findMany({
      where: { isActive: true },
      orderBy: { sortOrder: 'asc' },
      include: { mapMonsters: { include: { monster: { select: { id: true, code: true, nameVi: true } } } } },
    }),
    prisma.userMap.findMany({ where: { userId } }),
  ]);
  const byMap = new Map(mine.map((m) => [m.mapId, m]));
  res.json({
    maps: maps.map(({ mapMonsters, ...m }) => {
      const p = byMap.get(m.id);
      return {
        ...m,
        monsters: mapMonsters.map((mm) => ({ ...mm.monster, totalToSpawn: mm.totalToSpawn })),
        progress: {
          isUnlocked: p?.isUnlocked ?? false,
          bestTimeSec: p?.bestTimeSec ?? null,
          timesPlayed: p?.timesPlayed ?? 0,
          timesWon: p?.timesWon ?? 0,
          firstClearedAt: p?.firstClearedAt ?? null,
        },
      };
    }),
  });
}));

// Bảng xếp hạng thắng nhanh nhất (top 20, mỗi người 1 dòng)
router.get('/ranking', asyncHandler(async (req,res)=>{
  const leaders=await prisma.playerProfile.findMany({
    where:{OR:[{totalMatches:{gt:0}},{rankPoints:{gt:0}}],user:{isBanned:false}},
    orderBy:[{rankPoints:'desc'},{totalWins:'desc'},{userId:'asc'}],take:20,
    select:{userId:true,displayName:true,rankPoints:true,totalWins:true},
  });
  res.json({entries:leaders.map((entry,i)=>({...entry,rank:i+1}))});
}));

router.get('/:id/leaderboard', asyncHandler(async (req, res) => {
  const mapId = parseIntId(req.params.id);
  const map = await prisma.gameMap.findUnique({ where: { id: mapId }, select: { id: true } });
  if (!map) throw notFound('MAP_NOT_FOUND');

  const best = await prisma.gameSession.groupBy({
    by: ['userId'],
    where: { mapId, status: 'win', user:{isBanned:false} },
    _min: { durationSec: true },
    orderBy: [{ _min: { durationSec: 'asc' } },{userId:'asc'}],
    take: 20,
  });
  const profiles = await prisma.playerProfile.findMany({
    where: { userId: { in: best.map((b) => b.userId) } },
    select: { userId: true, displayName: true },
  });
  const names = new Map(profiles.map((p) => [p.userId, p.displayName]));
  res.json({
    mapId,
    entries: best.map((b, i) => ({ rank: i + 1, userId: b.userId, displayName: names.get(b.userId), timeSec: b._min.durationSec })),
  });
}));

export default router;
