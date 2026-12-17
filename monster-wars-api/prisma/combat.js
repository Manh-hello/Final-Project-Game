import 'dotenv/config';
import { prisma } from '../src/db.js';
import { pathToFileURL } from 'node:url';

const kits = [
  ['Dragon',120,150,6,[
    ['dragon_attack','Cào','Chém xuyên mục tiêu',32,0,.48,0,.5,'dragon_nor'],
    ['fire_breath','Phun lửa','Thiêu đốt kẻ địch',45,15,2,0,.9,'fire-breath'],
    ['fire_ball','Hỏa cầu','Nổ khi trúng mục tiêu',60,22,3,10,.8,'dragon_meteor'],
    ['dragon_echo','Thét','Đẩy lùi và làm choáng',55,30,6,8,.7,'dragon_echo']]],
  ['Wolf',100,100,8,[
    ['wind_slash','Vuốt lửa','Cào nhanh',30,0,.36,0,.45,'WolfClaw'],
    ['wolf_fang','Nanh lửa','Cắn và hút máu',54,14,2,0,.6,'WolfFang'],
    ['wolf_howl','Hú trăng','Sóng âm làm chậm',38,18,3,9,.75,'WolfHowl'],
    ['wolf_dash','Lướt lửa','Lao tới xuyên địch',68,24,5,0,.45,'WolfDash']]],
  ['CarnivorousPlant',180,130,5,[
    ['thorn_vine','Dây gai','Quất dây làm chậm',38,0,.6,0,.6,'PlantThornWhip'],
    ['plant_venom','Phun độc','Gây độc theo thời gian',32,12,2,9,.75,'PlantVenom'],
    ['plant_bite','Cắn nghiền','Cắn và làm choáng',75,20,3,0,.45,'PlantBite'],
    ['plant_heal','Hoa hồi phục','Hồi 30% máu tối đa',0,30,8,0,.9,'PlantHeal']]]
];
const regions = [
  [['Mushroom','Nấm tinh'],['Toad','Cóc độc'],['Treant','Cổ thụ']],
  [['Scorpion','Bọ cạp'],['Cobra','Hổ mang'],['Emperor','Hoàng đế cát']],
  [['Cub','Thú băng'],['Wraith','Hồn tuyết'],['Golem','Khổng lồ băng']]
];
export async function combat(tx) {
  for (const [code,baseHp,baseMana,moveSpeed,skills] of kits) {
    const {id:petId}=await tx.pet.update({where:{code},data:{baseHp,baseMana,moveSpeed}});
    const owners=await tx.userPet.findMany({where:{petId},select:{id:true}});
    // Move the original fireball first, preserving existing upgrade levels.
    for (const slotIndex of [2,0,1,3]) {
      const [key,nameVi,description,damage,manaCost,cooldown,speed,lifeTime,effectPrefab]=skills[slotIndex];
      const data={nameVi,description,damage,manaCost,cooldown,speed,lifeTime,effectPrefab};
      const {id:skillId}=await tx.skill.upsert({where:{code:key},update:data,create:{code:key,...data}});
      await tx.petSkill.upsert({where:{petId_skillId:{petId,skillId}},update:{slotIndex},create:{petId,skillId,slotIndex}});
      if(owners.length) await tx.userPetSkill.createMany({data:owners.map(o=>({userPetId:o.id,skillId})),skipDuplicates:true});
    }
  }
  const slime=await tx.monster.findUniqueOrThrow({where:{code:'Slime'},include:{drops:true}});
  for (const [i,region] of regions.entries()) {
    const {id:mapId}=await tx.gameMap.findUniqueOrThrow({where:{code:'GamePlayMap'+(i+1)}});
    await tx.mapMonster.update({where:{mapId_monsterId:{mapId,monsterId:slime.id}},data:{totalToSpawn:2,maxAlive:2,spawnInterval:1}});
    for(const [rank,[code,nameVi]] of region.entries()){
      const data={nameVi,maxHp:[60,95,300][rank]+[15,25,110][rank]*i,attackDamage:[6,9,14][rank]+2*i,expReward:[6,10,35][rank],goldReward:[4,7,30][rank]};
      const {id:monsterId}=await tx.monster.upsert({where:{code},update:data,create:{code,...data}});
      const wave={totalToSpawn:[4,3,1][rank],maxAlive:[3,2,1][rank],spawnInterval:1};
      await tx.mapMonster.upsert({where:{mapId_monsterId:{mapId,monsterId}},update:wave,create:{mapId,monsterId,...wave}});
      for(const {itemId,dropRate} of slime.drops){
        const rate=rank===2?Math.min(1,Number(dropRate)*5):dropRate;
        await tx.monsterDrop.upsert({where:{monsterId_itemId:{monsterId,itemId}},update:{},create:{monsterId,itemId,dropRate:rate}});
      }
    }
  }
}
if(process.argv[1] && import.meta.url===pathToFileURL(process.argv[1]).href){
  try {await prisma.$transaction(combat,{timeout:30000}); console.log('Combat catalog updated');}
  finally {await prisma.$disconnect();}
}
