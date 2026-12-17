import { changeCurrency } from '../services/currency.js';
import { MAX_PET_LEVEL, expToNext } from '../utils/leveling.js';
import { gear,enhanced } from '../services/gear.js';
import { Router } from 'express';
import { z } from 'zod';
import { prisma } from '../db.js';
import { asyncHandler } from '../utils/asyncHandler.js';
import { validate } from '../middleware/validate.js';
import { requireAuth } from '../middleware/auth.js';
import { badRequest, notFound } from '../utils/httpError.js';
import { removeItem } from '../services/inventory.js';
import { addPetExp } from '../services/pets.js';
import { trackQuest } from '../services/quests.js';

const router = Router();
router.use(requireAuth);

// 4 tab: consumable | equipment | evolution_stone | material
router.get('/', asyncHandler(async (req, res) => {
  const category = ['consumable', 'equipment', 'evolution_stone', 'material'].includes(req.query.category)
    ? req.query.category : undefined;
  const rows = await prisma.userItem.findMany({
    where: { userId: req.user.id, quantity: { gt: 0 }, ...(category && { item: { category } }) },
    include: { item: true },
    orderBy: { itemId: 'asc' },
  });
  res.json({ items: rows.map(({item,quantity,equipped,enhancement})=>{
    const bonus=enhanced(item.code,enhancement);
    let description=item.description;
    if(bonus)description=bonus.hp?'+'+bonus.hp+' HP tối đa':bonus.mana?'+'+bonus.mana+' MP tối đa':'+'+bonus.speed+' tốc độ di chuyển';
    if(item.code==='health_fruit')description='Trong trận: hồi 30 HP.';
    if(item.code==='xp_crystal')description='Ngoài trận: +'+item.effectValue+' EXP. Trong trận: hồi 40 MP.';
    return {...item,quantity,equipped,enhancement,slot:bonus?.slot,description,
      quality:({common:'Thường',rare:'Hiếm',epic:'Sử thi',legendary:'Huyền thoại'})[item.rarity]};
  }) });
}));

const wear = z.object({itemCode:z.string().max(50), equipped:z.boolean()});
router.put('/equipment', validate(wear), asyncHandler(async (req,res)=>{
  const userId=req.user.id;
  const {itemCode,equipped}=req.body;
  if(!Object.hasOwn(gear,itemCode))throw badRequest('INVALID_GEAR','Trang bị không hợp lệ');
  const slot=gear[itemCode].slot;
  const codes=Object.keys(gear).filter(code=>gear[code].slot===slot);
  await prisma.$transaction(async tx=>{
    await tx.$queryRaw`SELECT id FROM users WHERE id=${userId} FOR UPDATE`;
    const owned=await tx.userItem.findFirst({where:{userId,quantity:{gt:0},item:{code:itemCode,category:'equipment',isActive:true}}});
    if(!owned)throw notFound('NO_GEAR','Bạn chưa sở hữu trang bị này');
    if(equipped)await tx.userItem.updateMany({where:{userId,equipped:true,item:{code:{in:codes}}},data:{equipped:false}});
    await tx.userItem.update({where:{userId_itemId:{userId,itemId:owned.itemId}},data:{equipped}});
  });
  res.json({itemCode,equipped,slot});
}));

const useSchema = z.object({
  itemCode: z.string().min(1).max(50),
  quantity: z.number().int().min(1).max(999).default(1),
  userPetId: z.coerce.bigint().positive().optional(),
});

// Dùng vật phẩm ngoài trận. Hiện hỗ trợ grant_exp (cần userPetId).
// heal_hp / restore_mana chỉ dùng trong trận -> client xử lý, server không cho dùng ngoài trận.
router.post('/use', validate(useSchema), asyncHandler(async (req, res) => {
  const userId = req.user.id;
  const { itemCode, quantity, userPetId } = req.body;

  const item = await prisma.item.findUnique({ where: { code: itemCode } });
  if (!item || !item.isActive) throw notFound('ITEM_NOT_FOUND', 'Vật phẩm không tồn tại');
  if (item.effectType !== 'grant_exp') throw badRequest('NOT_USABLE_HERE', 'Vật phẩm này không dùng được ngoài trận');
  if (!userPetId) throw badRequest('PET_REQUIRED', 'Cần chọn thú');

  const out = await prisma.$transaction(async (tx) => {
    await tx.$queryRaw`SELECT id FROM users WHERE id=${userId} FOR UPDATE`;
    const pet = await tx.userPet.findFirst({ where: { id: userPetId, userId } });
    if (!pet) throw notFound('PET_NOT_FOUND', 'Bạn không sở hữu thú này');
    if(pet.level>=MAX_PET_LEVEL)throw badRequest('MAX_LEVEL','Thú đã đạt cấp tối đa. Hãy chọn thú khác.');
    let needed=-pet.exp;
    for(let level=pet.level;level<MAX_PET_LEVEL;level++)needed+=expToNext(level);
    if(quantity>Math.ceil(needed/item.effectValue))throw badRequest('EXCESS','Số lượng vượt nhu cầu lên cấp tối đa.');
    await removeItem(tx, userId, item.id, quantity);
    const lvl = await addPetExp(tx, userPetId, item.effectValue * quantity);
    await trackQuest(tx, userId, 'reach_level', lvl.level, { absolute: true });
    return lvl;
  });
  res.json({ used: { itemCode, quantity }, pet: { id: userPetId, ...out } });
}));

const enhance=z.object({itemCode:z.string().max(50),level:z.number().int().min(0).max(4)});
router.post('/enhance',validate(enhance),asyncHandler(async(req,res)=>{
  const userId=req.user.id,{itemCode,level}=req.body;
  if(!Object.hasOwn(gear,itemCode))throw badRequest('INVALID_GEAR','Trang bị không hợp lệ');
  await prisma.$transaction(async tx=>{
    await tx.$queryRaw`SELECT id FROM users WHERE id=${userId} FOR UPDATE`;
    const result=await tx.userItem.updateMany({where:{userId,quantity:{gt:0},item:{code:itemCode,isActive:true},
      enhancement:level},data:{enhancement:{increment:1}}});
    if(!result.count)throw badRequest('STALE','Kiểm tra lại trang bị và cấp hiện tại.');
    const stone=await tx.item.findUniqueOrThrow({where:{code:'upgrade_stone'}});
    await changeCurrency(tx,userId,'gold',-150*(level+1),'upgrade',stone.id);
    await removeItem(tx,userId,stone.id,level+1);
  });
  res.json({itemCode,enhancement:level+1});
}));
export default router;
