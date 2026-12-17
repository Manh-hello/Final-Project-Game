import 'dotenv/config';
import { prisma } from '../src/db.js';
import { pathToFileURL } from 'node:url';

export async function progression(tx) {
  const forms={
    Dragon:['Rồng Địa Ngục','Rồng Dung Nham','Hỏa Long Đế'],
    Wolf:['Sói','Sói Ma Diễm','Lang Vương'],
    CarnivorousPlant:['Hoa ăn thịt','Hoa Kịch Độc','Nữ Hoàng Gai']
  };
  for(const [code,names] of Object.entries(forms)){
    const {id:petId}=await tx.pet.findUniqueOrThrow({where:{code}});
    for(const [i,nameVi] of names.entries()){
      await tx.petEvolution.update({where:{petId_stage:{petId,stage:i+1}},data:{nameVi}});
    }
  }
  await tx.item.update({where:{code:'starter_charm'},data:{description:'+15 HP tối đa'}});
  for(const [boss,code,nameVi,description] of [
    ['Treant','forest_gem','Ngọc cổ thụ','+30 MP tối đa'],
    ['Emperor','sand_boots','Giày cát','+1 tốc độ di chuyển'],
    ['Golem','frost_charm','Bùa băng','+35 HP tối đa']
  ]){
    const data={nameVi,description,category:'equipment',rarity:'rare'};
    const {id:itemId}=await tx.item.upsert({where:{code},update:data,create:{code,...data}});
    const {id:monsterId}=await tx.monster.findUniqueOrThrow({where:{code:boss}});
    await tx.monsterDrop.upsert({where:{monsterId_itemId:{monsterId,itemId}},update:{dropRate:1},create:{monsterId,itemId,dropRate:1}});
  }
}
if(process.argv[1] && import.meta.url===pathToFileURL(process.argv[1]).href){
  try{
    const cols=await prisma.$queryRawUnsafe("SHOW COLUMNS FROM user_items LIKE 'equipped'");
    if(!cols.length) await prisma.$executeRawUnsafe('ALTER TABLE user_items ADD COLUMN equipped BOOLEAN NOT NULL DEFAULT FALSE');
    await prisma.$transaction(progression,{timeout:30000});
  }finally{await prisma.$disconnect();}
}
