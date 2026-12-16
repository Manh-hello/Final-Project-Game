/** Tính giá trị hiện tại của từng metric thành tựu. */
async function metricValues(tx, userId) {
  const [profile, petsOwned, mapsCleared] = await Promise.all([
    tx.playerProfile.findUnique({ where: { userId } }),
    tx.userPet.count({ where: { userId } }),
    tx.userMap.count({ where: { userId, firstClearedAt: { not: null } } }),
  ]);
  return {
    total_kills: profile.totalKills,
    total_wins: profile.totalWins,
    total_matches: profile.totalMatches,
    pets_owned: petsOwned,
    total_exp: Number(profile.totalExp),
    playtime_sec: profile.totalPlaytimeSec,
    maps_cleared: mapsCleared,
  };
}

/**
 * Đồng bộ tiến độ thành tựu; trả về danh sách thành tựu vừa mở khóa lần này.
 * Gọi sau mỗi thay đổi (kết thúc ván, nhận thú...).
 */
export async function syncAchievements(tx, userId) {
  const [values, all, mine] = await Promise.all([
    metricValues(tx, userId),
    tx.achievement.findMany(),
    tx.userAchievement.findMany({ where: { userId } }),
  ]);
  const byId = new Map(mine.map((m) => [m.achievementId, m]));
  const newlyUnlocked = [];

  for (const a of all) {
    const progress = Math.min(values[a.metric] ?? 0, a.targetValue);
    const row = byId.get(a.id);
    const reached = progress >= a.targetValue;
    if (!row) {
      await tx.userAchievement.create({
        data: { userId, achievementId: a.id, progress, unlockedAt: reached ? new Date() : null },
      });
      if (reached) newlyUnlocked.push({ id: a.id, code: a.code, nameVi: a.nameVi });
    } else if (row.progress !== progress || (reached && !row.unlockedAt)) {
      await tx.userAchievement.update({
        where: { userId_achievementId: { userId, achievementId: a.id } },
        data: { progress, unlockedAt: row.unlockedAt ?? (reached ? new Date() : null) },
      });
      if (reached && !row.unlockedAt) newlyUnlocked.push({ id: a.id, code: a.code, nameVi: a.nameVi });
    }
  }
  return newlyUnlocked;
}
