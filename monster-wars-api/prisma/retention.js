import 'dotenv/config';
import { prisma } from '../src/db.js';
import { pathToFileURL } from 'node:url';

export async function retention(tx) {
  const tasks=[
    ['daily_collect','Tích trữ','collect_item',4,220,3],
    ['daily_play_2','Hoàn thành trận PvE','play_matches',2,200,3],
    ['weekly_evolve_1','Thắng trận PvE','win_matches',5,500,8],
    ...[5,12,25].map(n=>['weekly_play_'+n,'Hoàn thành trận PvE','play_matches',n,n*40,n])
  ];
  for(const [code,title,objective,targetValue,rewardGold,rewardGems] of tasks){
    const q={code,title,description:objective==='collect_item'?'Nhặt 4 vật phẩm':title+' × '+targetValue,
      objective,targetValue,rewardGold,rewardGems,period:code.split('_')[0]};
    await tx.quest.upsert({where:{code},update:q,create:q});
  }
  await tx.achievement.update({where:{code:'pets_5'},data:{targetValue:3,description:'Sở hữu 3 thú khác nhau'}});
  for(const [targetValue,nameVi,sortOrder] of [[50,'Tân binh',7],[500,'Bậc thầy săn quái',8]]){
    const a={code:'kill_'+targetValue,nameVi,sortOrder,metric:'total_kills',targetValue,
      description:'Hạ tổng cộng '+targetValue+' quái',rewardGold:targetValue*4,rewardGems:targetValue/10};
    await tx.achievement.upsert({where:{code:a.code},update:a,create:a});
  }
}

if(process.argv[1] && import.meta.url===pathToFileURL(process.argv[1]).href){
  try { await prisma.$transaction(retention); } finally { await prisma.$disconnect(); }
}
