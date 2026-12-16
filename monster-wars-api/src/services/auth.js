import crypto from 'node:crypto';
import jwt from 'jsonwebtoken';
import { config } from '../config.js';
import { unauthorized } from '../utils/httpError.js';

const sha256 = (s) => crypto.createHash('sha256').update(s).digest('hex');

export async function issueTokens(tx, user) {
  const accessToken = jwt.sign({ sub: String(user.id), role: user.role }, config.jwtSecret, { expiresIn: config.accessTtl });
  const refreshToken = crypto.randomBytes(48).toString('base64url');
  await tx.refreshToken.create({
    data: {
      userId: user.id,
      tokenHash: sha256(refreshToken),
      expiresAt: new Date(Date.now() + config.refreshTtlDays * 86400000),
    },
  });
  return { accessToken, refreshToken, tokenType: 'Bearer', expiresIn: config.accessTtl };
}

/** Xác thực + thu hồi refresh token cũ (rotation). Trả về user. */
export async function consumeRefreshToken(tx, token) {
  const row = await tx.refreshToken.findUnique({ where: { tokenHash: sha256(token) }, include: { user: true } });
  if (!row || row.revoked || row.expiresAt < new Date() || row.user.isBanned) {
    throw unauthorized('REFRESH_INVALID', 'Refresh token không hợp lệ');
  }
  // updateMany có điều kiện revoked=false để chống dùng lại song song
  const r = await tx.refreshToken.updateMany({ where: { id: row.id, revoked: false }, data: { revoked: true } });
  if (r.count === 0) throw unauthorized('REFRESH_INVALID', 'Refresh token không hợp lệ');
  return row.user;
}

export async function revokeRefreshToken(tx, token) {
  await tx.refreshToken.updateMany({ where: { tokenHash: sha256(token) }, data: { revoked: true } });
}
