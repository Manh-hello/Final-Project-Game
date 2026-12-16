import { Router } from 'express';
import { prisma } from '../db.js';
import { asyncHandler } from '../utils/asyncHandler.js';

// Dữ liệu tĩnh công khai (client tải 1 lần khi khởi động)
const router = Router();

router.get('/pets', asyncHandler(async (_req, res) => {
  res.json({
    pets: await prisma.pet.findMany({
      where: { isActive: true },
      include: { evolutions: { orderBy: { stage: 'asc' } }, skills: { include: { skill: true }, orderBy: { slotIndex: 'asc' } } },
      orderBy: { id: 'asc' },
    }),
  });
}));

router.get('/items', asyncHandler(async (_req, res) => {
  res.json({ items: await prisma.item.findMany({ where: { isActive: true }, orderBy: { id: 'asc' } }) });
}));

router.get('/skills', asyncHandler(async (_req, res) => {
  res.json({ skills: await prisma.skill.findMany({ orderBy: { id: 'asc' } }) });
}));

router.get('/monsters', asyncHandler(async (_req, res) => {
  res.json({ monsters: await prisma.monster.findMany({ where: { isActive: true }, orderBy: { id: 'asc' } }) });
}));

export default router;
