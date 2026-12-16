import { HttpError } from '../utils/httpError.js';

/** Thêm vật phẩm (xếp chồng, không vượt max_stack). */
export async function addItem(tx, userId, itemId, qty) {
  if (qty <= 0) return;
  const item = await tx.item.findUnique({ where: { id: itemId }, select: { maxStack: true } });
  if (!item) throw new HttpError(404, 'ITEM_NOT_FOUND', 'Vật phẩm không tồn tại');
  await tx.userItem.upsert({
    where: { userId_itemId: { userId, itemId } },
    create: { userId, itemId, quantity: Math.min(qty, item.maxStack) },
    update: { quantity: { increment: qty } },
  });
  // Nếu vượt trần xếp chồng thì cắt về max_stack
  await tx.userItem.updateMany({
    where: { userId, itemId, quantity: { gt: item.maxStack } },
    data: { quantity: item.maxStack },
  });
}

/** Trừ vật phẩm nguyên tử; lỗi 400 nếu không đủ. Dòng về 0 sẽ bị xóa. */
export async function removeItem(tx, userId, itemId, qty) {
  if (qty <= 0) return;
  const r = await tx.userItem.updateMany({
    where: { userId, itemId, quantity: { gte: qty } },
    data: { quantity: { decrement: qty } },
  });
  if (r.count === 0) throw new HttpError(400, 'NOT_ENOUGH_ITEM', 'Không đủ vật phẩm');
  await tx.userItem.deleteMany({ where: { userId, itemId, quantity: 0 } });
}
