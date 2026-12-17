import { HttpError } from '../utils/httpError.js';

/** Thêm vật phẩm (xếp chồng, không vượt max_stack). */
export async function addItem(tx, userId, itemId, qty) {
  if (qty<=0) return 0;
  const item=await tx.item.findUniqueOrThrow({where:{id:itemId},select:{maxStack:true}});
  const current=await tx.userItem.upsert({where:{userId_itemId:{userId,itemId}},
    create:{userId,itemId,quantity:0},update:{quantity:{increment:0}}});
  const received=Math.max(0,Math.min(qty,item.maxStack-current.quantity));
  if(received)await tx.userItem.update({where:{userId_itemId:{userId,itemId}},data:{quantity:{increment:received}}});
  return received;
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
