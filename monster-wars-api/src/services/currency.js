import { HttpError } from '../utils/httpError.js';

/**
 * Cộng/trừ vàng hoặc đá một cách nguyên tử và ghi sổ cái.
 * Phải gọi bên trong prisma.$transaction (tx).
 * amount < 0: chi tiêu -> lỗi 402 nếu không đủ.
 */
export async function changeCurrency(tx, userId, currency, amount, reason, refId = null) {
  if (!Number.isInteger(amount) || amount === 0) return;
  const field = currency; // 'gold' | 'gems' trùng tên cột trong PlayerProfile
  const conv = (n) => (currency === 'gold' ? BigInt(n) : n);

  if (amount < 0) {
    const r = await tx.playerProfile.updateMany({
      where: { userId, [field]: { gte: conv(-amount) } },
      data: { [field]: { decrement: conv(-amount) } },
    });
    if (r.count === 0) {
      throw new HttpError(402, 'NOT_ENOUGH_CURRENCY', currency === 'gold' ? 'Không đủ vàng' : 'Không đủ gem');
    }
  } else {
    await tx.playerProfile.update({ where: { userId }, data: { [field]: { increment: conv(amount) } } });
  }

  const p = await tx.playerProfile.findUnique({ where: { userId }, select: { [field]: true } });
  await tx.currencyLedger.create({
    data: { userId, currency, amount, balanceAfter: BigInt(p[field]), reason, refId: refId != null ? BigInt(refId) : null },
  });
}
