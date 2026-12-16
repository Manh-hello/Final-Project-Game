import jwt from 'jsonwebtoken';
import { config } from '../config.js';
import { unauthorized, forbidden } from '../utils/httpError.js';

export function requireAuth(req, _res, next) {
  const header = req.headers.authorization || '';
  const [scheme, token] = header.split(' ');
  if (scheme !== 'Bearer' || !token) return next(unauthorized());
  try {
    const payload = jwt.verify(token, config.jwtSecret);
    req.user = { id: Number(payload.sub), role: payload.role };
    next();
  } catch {
    next(unauthorized('TOKEN_INVALID', 'Token hết hạn hoặc không hợp lệ'));
  }
}

export const requireAdmin = (req, _res, next) =>
  req.user?.role === 'admin' ? next() : next(forbidden());
