import { Router } from 'express';
import { addItem } from '../services/inventory.js';
import bcrypt from 'bcryptjs';
import { z } from 'zod';
import { prisma } from '../db.js';
import { config } from '../config.js';
import { asyncHandler } from '../utils/asyncHandler.js';
import { validate } from '../middleware/validate.js';
import { conflict, unauthorized, forbidden } from '../utils/httpError.js';
import { createPlayer } from '../services/player.js';
import { issueTokens, consumeRefreshToken, revokeRefreshToken } from '../services/auth.js';

const router = Router();

const registerSchema = z.object({
  username: z.string().trim().min(3).max(30).regex(/^[A-Za-z0-9_]+$/, 'Chỉ gồm chữ, số, dấu _'),
  email: z.string().trim().toLowerCase().email().max(255),
  password: z.string().min(8).max(72),
  displayName: z.string().trim().min(1).max(30).optional(),
  starterPetCode: z.enum(['Dragon', 'Wolf', 'CarnivorousPlant']).optional(),
});

router.post('/register', validate(registerSchema), asyncHandler(async (req, res) => {
  const { username, email, password, displayName, starterPetCode } = req.body;
  const dup = await prisma.user.findFirst({ where: { OR: [{ username }, { email }] }, select: { username: true } });
  if (dup) throw conflict('ACCOUNT_EXISTS', 'Tên đăng nhập hoặc email đã được dùng');

  const passwordHash = await bcrypt.hash(password, config.bcryptRounds);
  const result = await prisma.$transaction(async (tx) => {
    const user = await createPlayer(tx, { username, email, passwordHash, displayName, starterPetCode });
    const tokens = await issueTokens(tx, user);
    return { user, tokens };
  }, { timeout: 15000 });

  res.status(201).json({
    user: { id: result.user.id, username, email, role: result.user.role },
    ...result.tokens,
  });
}));

const loginSchema = z.object({
  login: z.string().trim().min(1), // username hoặc email
  password: z.string().min(1),
});

router.post('/login', validate(loginSchema), asyncHandler(async (req, res) => {
  const { login, password } = req.body;
  const user = await prisma.user.findFirst({
    where: { OR: [{ username: login }, { email: login.toLowerCase() }] },
  });
  // so sánh hash kể cả khi không có user để tránh lộ thông tin qua thời gian phản hồi
  const ok = await bcrypt.compare(password, user?.passwordHash ?? '$2a$10$invalidinvalidinvalidinvalidinvalidinvalidinvalidinvali');
  if (!user || !ok) throw unauthorized('BAD_CREDENTIALS', 'Sai tài khoản hoặc mật khẩu');
  if (user.isBanned) throw forbidden('BANNED', 'Tài khoản đã bị khóa');

  const tokens = await prisma.$transaction(async (tx) => {
    const now = new Date();
    const offset = config.tzOffsetMinutes * 60000;
    const day = new Date(Math.floor((now.getTime()+offset)/86400000)*86400000-offset);
    const first = await tx.user.updateMany({where:{id:user.id,OR:[{lastLoginAt:null},{lastLoginAt:{lt:day}}]},data:{lastLoginAt:now}});
    if (first.count) {
      const crystal = await tx.item.findUnique({where:{code:'xp_crystal'}});
      if(crystal) await addItem(tx,user.id,crystal.id,1);
    } else await tx.user.update({where:{id:user.id},data:{lastLoginAt:now}});
    return issueTokens(tx, user);
  });
  res.json({ user: { id: user.id, username: user.username, email: user.email, role: user.role }, ...tokens });
}));

const refreshSchema = z.object({ refreshToken: z.string().min(20) });

router.post('/refresh', validate(refreshSchema), asyncHandler(async (req, res) => {
  const tokens = await prisma.$transaction(async (tx) => {
    const user = await consumeRefreshToken(tx, req.body.refreshToken);
    return issueTokens(tx, user);
  });
  res.json(tokens);
}));

router.post('/logout', validate(refreshSchema), asyncHandler(async (req, res) => {
  await prisma.$transaction((tx) => revokeRefreshToken(tx, req.body.refreshToken));
  res.status(204).end();
}));

export default router;
