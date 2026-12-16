import { badRequest } from './httpError.js';

// ID dạng BigInt trong URL (user_pets.id, game_sessions.id)
export function parseBigId(value, name = 'id') {
  if (!/^\d{1,18}$/.test(String(value))) throw badRequest('INVALID_ID', `${name} không hợp lệ`);
  return BigInt(value);
}
export function parseIntId(value, name = 'id') {
  if (!/^\d{1,9}$/.test(String(value))) throw badRequest('INVALID_ID', `${name} không hợp lệ`);
  return Number(value);
}
