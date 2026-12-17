import { createHash } from 'node:crypto';
import { dailyKey, weeklyKey } from '../utils/period.js';
import { config } from '../config.js';
import { changeCurrency } from './currency.js';
import { addItem } from './inventory.js';
import { conflict } from '../utils/httpError.js';

export const cycle = [
  {gold:100,label:'100 coin'}, {gems:3,label:'3 gem'},
  {code:'upgrade_stone',qty:2,label:'2 đá cường hóa'}, {gold:250,label:'250 coin'},
  {code:'xp_crystal',qty:4,label:'4 tinh thể'}, {gems:6,label:'6 gem'},
  {code:'evolution_stone',qty:2,label:'2 đá tiến hóa'}
];
const pool=['daily_win_3','daily_collect','daily_play_2'];
export function rotation(day=dailyKey()){
  return createHash('sha256').update(day).digest()[0];
}
export function visibleQuest(code,day=dailyKey()){
  return !pool.includes(code)||code===pool[rotation(day)%pool.length];
}
export function offerToday(code,price,day=dailyKey()){
  const sale=['health_fruit','xp_crystal','upgrade_stone','evolution_stone'][rotation(day)%4]===code;
  return sale?{...price,gold:Math.round(price.gold*.8),sale}:price;
}
export async function activities(tx,userId,now=new Date()){
  const day=dailyKey(now),week=weeklyKey(now);
  // Monday at local midnight. Every win includes the final boss in a full-clear map.
  const monday=new Date(day+'T00:00:00Z');
  monday.setUTCDate(monday.getUTCDate()-(monday.getUTCDay()+6)%7);
  const from=new Date(+monday-config.tzOffsetMinutes*60000);
  const index=Number(week.slice(-2))%3;
  const where={status:'win',map:{code:'GamePlayMap'+(index+1)},endedAt:{gte:from,lt:new Date(+from+604800000)}};
  const [days,mine,wins,contribution]=await Promise.all([
    tx.rewardReceipt.count({where:{kind:'daily',userId}}),
    tx.rewardReceipt.findMany({where:{userId,OR:[{kind:'daily',key:day},{kind:'raid',key:week}]},select:{kind:true}}),
    tx.gameSession.count({where}),
    tx.gameSession.count({where:{...where,userId}}),
  ]);
  const claimed=mine.some(a=>a.kind==='daily');
  const slot=(days-(claimed?1:0))%cycle.length;
  const boss=['Cổ thụ','Hoàng đế cát','Khổng lồ băng'][index];
  return {day,week,slot,claimed,days:cycle.map(a=>a.label),boss,map:index+1,wins,goal:5,contribution,raidClaimed:mine.some(a=>a.kind==='raid')};
}
export async function claimActivity(tx,userId,kind,key){
  await tx.$queryRaw`SELECT id FROM users WHERE id=${userId} FOR UPDATE`;
  const a=await activities(tx,userId);
  const daily=kind==='daily';
  if(key!==(daily?a.day:a.week))throw conflict('PERIOD','Đã sang kỳ mới, hãy mở lại Sổ tay.');
  if(daily?a.claimed:a.raidClaimed)throw conflict('CLAIMED','Bạn đã nhận quà kỳ này.');
  if(!daily && (a.wins<a.goal||!a.contribution))throw conflict('LOCKED','Cần đủ chiến thắng cộng đồng và ít nhất một lần đóng góp.');
  const award=daily?cycle[a.slot]:{gold:450,gems:8,label:'450 coin + 8 gem'};
  if(award.code){
    const item=await tx.item.findUniqueOrThrow({where:{code:award.code}});
    if(await addItem(tx,userId,item.id,award.qty)!==award.qty)
      throw conflict('FULL','Hãy dành đủ chỗ trong túi rồi nhận lại.');
  }
  await changeCurrency(tx,userId,'gold',award.gold||0,'quest');
  await changeCurrency(tx,userId,'gems',award.gems||0,'quest');
  await tx.rewardReceipt.create({data:{kind,key,userId,payload:JSON.stringify(award)}});
  return {label:award.label};
}
