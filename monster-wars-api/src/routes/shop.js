import { offerToday } from '../services/activities.js';
import { Router } from 'express';
import { z } from 'zod';
import { prisma } from '../db.js';
import { requireAuth } from '../middleware/auth.js';
import { validate } from '../middleware/validate.js';
import { asyncHandler } from '../utils/asyncHandler.js';
import { badRequest, conflict } from '../utils/httpError.js';
import { changeCurrency } from '../services/currency.js';
import { gear } from '../services/gear.js';

const router = Router();
router.use(requireAuth);

const prices = {
  health_fruit:    { gold: 30,   gems: 1,  info: 'Hồi 30 HP trong trận' },
  xp_crystal:      { gold: 80,   gems: 2,  info: 'Tăng EXP hoặc hồi 40 MP trong trận' },
  upgrade_stone:   { gold: 150,  gems: 3,  info: 'Dùng để nâng cấp kỹ năng' },
  evolution_stone: { gold: 500,  gems: 10, info: 'Nguyên liệu tiến hóa thú' },
  starter_charm:   { gold: 450,  gems: 9 },
  forest_gem:      { gold: 1200, gems: 24 },
  sand_boots:      { gold: 1500, gems: 30 },
  frost_charm:     { gold: 2000, gems: 40 },
};

async function version(tx,userId) {
  const last=await tx.currencyLedger.findFirst({where:{userId,reason:'shop'},orderBy:{id:'desc'},select:{id:true}});
  return String(last?.id??0);
}

async function catalog(tx,userId) {
  const profile=await tx.playerProfile.findUniqueOrThrow({where:{userId},select:{gold:true,gems:true}});
  const items=await tx.item.findMany({where:{code:{in:Object.keys(prices)},isActive:true},
    include:{userItems:{where:{userId},select:{quantity:true}}}});
  const offers=Object.entries(prices).flatMap(([code,cost])=>{
    const item=items.find(i=>i.code===code);
    if(!item)return [];
    const g=gear[code];
    const info=g ? g.slot+'  •  +'+(g.hp?g.hp+' HP':g.mana?g.mana+' MP':g.speed+' tốc độ') : cost.info;
    return [{code,nameVi:item.nameVi,...offerToday(code,cost),info,owned:item.userItems[0]?.quantity??0,
      limit:g?1:item.maxStack,equipment:!!g}];
  });
  return {profile:{gold:String(profile.gold),gems:profile.gems},offers,version:await version(tx,userId)};
}

router.get('/',asyncHandler(async(req,res)=>{
  res.json(await prisma.$transaction(tx=>catalog(tx,req.user.id)));
}));

const order=z.object({
  code:z.enum(Object.keys(prices)), currency:z.enum(['gold','gems']),
  quantity:z.number().int().min(1).max(99), unitPrice:z.number().int().positive(),
  version:z.string().regex(/^\d{1,20}$/)
}).strict();

router.post('/buy',validate(order),asyncHandler(async(req,res)=>{
  const userId=req.user.id;
  const {code,currency,quantity,unitPrice}=req.body;
  const price=offerToday(code,prices[code])[currency];
  if(price!==unitPrice)throw conflict('PRICE_CHANGED','Giá đã thay đổi. Hãy tải lại cửa hàng.');
  const result=await prisma.$transaction(async tx=>{
    // Serialize purchases per account. Replaying a receipt cannot charge twice.
    await tx.$queryRaw`SELECT id FROM users WHERE id=${userId} FOR UPDATE`;
    if((await version(tx,userId))!==req.body.version)
      throw conflict('STALE_ORDER','Đã có giao dịch mới. Hãy kiểm tra lại túi đồ.');
    const item=await tx.item.findFirst({where:{code,isActive:true}});
    if(!item)throw badRequest('UNAVAILABLE','Vật phẩm đã ngừng bán.');
    const itemId=item.id;
    const limit=gear[code]?1:item.maxStack;
    await tx.userItem.upsert({where:{userId_itemId:{userId,itemId}},create:{userId,itemId,quantity:0},update:{quantity:{increment:0}}});
    if(quantity>limit)throw badRequest('FULL','Vượt giới hạn túi đồ.');
    const added=await tx.userItem.updateMany({where:{userId,itemId,quantity:{lte:limit-quantity}},data:{quantity:{increment:quantity}}});
    if(!added.count)throw badRequest('FULL',gear[code]?'Bạn đã có trang bị này.':'Vượt giới hạn túi đồ.');
    await changeCurrency(tx,userId,currency,-price*quantity,'shop',itemId);
    return catalog(tx,userId);
  });
  res.json(result);
}));

export default router;
