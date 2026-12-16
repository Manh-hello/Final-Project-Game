import 'dotenv/config';

const required = (name, fallback) => {
  const v = process.env[name] ?? fallback;
  if (v === undefined || v === '') throw new Error(`Thiếu biến môi trường: ${name}`);
  return v;
};

const isProd = process.env.NODE_ENV === 'production';

export const config = {
  isProd,
  port: Number(process.env.PORT || 3000),
  jwtSecret: required('JWT_SECRET', isProd ? undefined : 'dev-only-secret-change-me'),
  accessTtl: process.env.ACCESS_TOKEN_TTL || '15m',
  refreshTtlDays: Number(process.env.REFRESH_TOKEN_TTL_DAYS || 30),
  bcryptRounds: Number(process.env.BCRYPT_ROUNDS || 10),
  corsOrigin: process.env.CORS_ORIGIN || '*',
  // Múi giờ dùng để reset nhiệm vụ ngày/tuần (mặc định UTC+7 - Việt Nam)
  tzOffsetMinutes: Number(process.env.TZ_OFFSET_MINUTES || 420),
  // Chỉ chấp nhận "win" khi client báo đã hạ đủ số quái của map (chống gian lận bảng xếp hạng)
  requireFullClear: (process.env.REQUIRE_FULL_CLEAR ?? 'true') === 'true',
  // Điểm hạng mỗi trận
  rankPointsWin: Number(process.env.RANK_POINTS_WIN || 20),
};
