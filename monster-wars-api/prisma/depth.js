import 'dotenv/config';
import { prisma } from '../src/db.js';
import { pathToFileURL } from 'node:url';
import { grantPet } from '../src/services/pets.js';

export async function depth(tx){
  const info={nameVi:'Bạch Hổ Băng',element:'ice',rarity:'legendary',baseHp:145,baseMana:135,
    manaRegen:7,moveSpeed:7,isStarter:false};
  const pet=await tx.pet.upsert({where:{code:'FrostCub'},update:info,create:{code:'FrostCub',...info}});
  const petId=pet.id;
  await tx.pet.update({where:{code:'Wolf'},data:{element:'wind'}});
  const stone=await tx.item.findUniqueOrThrow({where:{code:'evolution_stone'}});
  for(const [stage,nameVi,statMultiplier,requiredLevel,goldCost,stoneQty] of [
    [1,info.nameVi,1,1,0,0],[2,'Hổ Sương Giá',1.25,10,1000,3],[3,'Bạch Hổ Cực Quang',1.6,25,3000,6]]){
    const data={stage,nameVi,statMultiplier,requiredLevel,goldCost,stoneQty,stoneItemId:stone.id};
    await tx.petEvolution.upsert({where:{petId_stage:{petId,stage}},update:data,create:{petId,...data}});
  }
  const skills=[
    ['ice_claw','Vuốt tuyết','Cào nhanh phía trước',35,0,.45,0,.45],
    ['ice_bite','Nanh băng','Cắn và làm chậm',52,14,2,0,.55],
    ['ice_wave','Sóng lạnh','Phóng băng làm chậm',48,20,3,11,.8],
    ['ice_roar','Bão tuyết','Gầm làm choáng và đẩy lùi',78,32,6,0,.6]
  ];
  for(const [slotIndex,[code,nameVi,description,damage,manaCost,cooldown,speed,lifeTime]] of skills.entries()){
    const data={nameVi,description,damage,manaCost,cooldown,speed,lifeTime};
    const {id:skillId}=await tx.skill.upsert({where:{code},update:data,create:{code,...data}});
    await tx.petSkill.upsert({where:{petId_skillId:{petId,skillId}},update:{slotIndex},create:{petId,skillId,slotIndex}});
  }
  for(const [code,rarity] of Object.entries({starter_charm:'common',forest_gem:'rare',sand_boots:'epic',frost_charm:'legendary'}))
    await tx.item.update({where:{code},data:{rarity}});
  const cleared=await tx.userMap.findMany({where:{map:{code:'GamePlayMap3'},timesWon:{gt:0}},select:{userId:true}});
  for(const {userId} of cleared){
    if(!await tx.userPet.findUnique({where:{userId_petId:{userId,petId}}}))await grantPet(tx,userId,petId);
  }
}
if(process.argv[1]&&import.meta.url===pathToFileURL(process.argv[1]).href){
  try{await prisma.$transaction(depth,{timeout:30000});}finally{await prisma.$disconnect();}
}
