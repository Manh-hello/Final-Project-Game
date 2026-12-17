import { randomUUID } from 'node:crypto';
import { Router } from 'express';
import { z } from 'zod';
import { prisma } from '../db.js';
import { requireAuth } from '../middleware/auth.js';
import { asyncHandler } from '../utils/asyncHandler.js';
import { validate } from '../middleware/validate.js';
import { conflict,badRequest } from '../utils/httpError.js';
import { addItem,removeItem } from '../services/inventory.js';
import { fighter } from '../services/fighter.js';
import { trackQuest } from '../services/quests.js';

const router=Router();
router.use(requireAuth);
const sessions=new Map(), rooms=new Map();
const vaults=[
  {code:'Mushroom',rarity:'Thường',level:3,kind:'health_fruit',count:4},
  {code:'Toad',rarity:'Hiếm',level:8,kind:'xp_crystal',count:3},
  {code:'Treant',rarity:'Sử thi',level:15,kind:'upgrade_stone',count:2}
];

async function deposit(id,loot,points=0) {
  return prisma.$transaction(async tx=>{
    for(const [code,qty] of Object.entries(loot)){
      const item=await tx.item.findUniqueOrThrow({where:{code}});
      await addItem(tx,id,item.id,qty);
      await trackQuest(tx,id,'collect_item',qty,{refId:item.id});
    }
    if(points)await tx.playerProfile.update({where:{userId:id},data:{rankPoints:{increment:points}}});
  });
}

function roomFor(now) {
  const open=[...rooms.values()].find(r=>now<r.start && r.team.length<6);
  if(open)return open;
  const r={id:randomUUID(),start:now+10000,end:now+85000,team:[],drops:[],serial:0,dropAt:now+15000};
  rooms.set(r.id,r);
  return r;
}

function spawnDrop(r,x,y){
  if(r.drops.length>=6)return;
  const roll=Math.random();
  r.drops.push({id:++r.serial,x,y,kind:roll<.5?'health_fruit':roll<.85?'xp_crystal':'upgrade_stone'});
}
const clamp=(x,a,b)=>Math.max(a,Math.min(b,x));
function advance(r,now){
  if(now<r.start || r.closed)return;
  const end=Math.min(now,r.end);
  if(end>=r.dropAt && end<r.end){
    spawnDrop(r,Math.random()*14-7,Math.random()*3);
    r.dropAt=end+9000;
  }
  for(const p of r.team){
    const dt=Math.max(0,end-p.tick)/1000;
    const move=Math.max(0,Math.min(end,p.seen+400)-Math.max(p.tick,p.stun))/1000;
    p.tick=end;
    if(p.left || end-p.seen>3000)continue;
    if(p.hp<=0){
      if(end<p.revive)continue;
      Object.assign(p,{hp:p.pet.maxHp,mp:p.pet.maxMana,x:p.origin,y:0,shield:end+1600});
      continue;
    }
    const speed=p.pet.speed*(end < p.slow ? .55 : 1);
    p.x=clamp(p.x+p.dx*move*speed,-8,8);
    p.y=clamp(p.y+p.dy*move*speed,0,3.6);
    p.mp=Math.min(p.pet.maxMana,p.mp+dt*p.pet.regen);
    p.hp=Math.min(p.pet.maxHp,p.hp+dt*p.pet.passiveHeal*p.pet.maxHp);
    for(const d of r.drops.slice()){
      if(Math.hypot(d.x-p.x,d.y-p.y)>.95)continue;
      r.drops.splice(r.drops.indexOf(d),1);
      p.bag[d.kind]=(p.bag[d.kind]||0)+1;
    }
  }
  if(end===r.end){
    r.closed=true;
    for(const p of r.team){
      p.place=1+r.team.filter(a=>!a.left && (a.kills>p.kills || a.kills===p.kills && a.damage>p.damage)).length;
      p.points=p.damage>0 && !p.left ? Math.min(12,p.kills*3)+(p.place===1?10:2) : 0;
    }
  }
}

function strike(r,p,index,now){
  const s=p.pet.skills[index];
  if(!s || now<r.start || r.closed || p.hp<=0 || now<p.stun || now<p.lock || now<p.next[index] || p.mp<s.manaCost)return;
  if(s.code==='plant_heal' && p.hp>=p.pet.maxHp)return;
  p.mp-=s.manaCost;
  p.next[index]=now+1000*s.cooldown;
  p.lock=now+280;
  p.shield=0;
  p.cast=index;
  p.seq++;
  p.castX=p.x;p.castY=p.y;p.castFace=p.face;
  if(s.code==='plant_heal'){
    p.hp=Math.min(p.pet.maxHp,p.hp+p.pet.maxHp*(.3+.02*(s.level-1)));
    return;
  }
  const reach=s.code==='fire_breath'?5:s.code==='wolf_dash'?4:s.speed>0?s.speed*s.lifeTime+1:2.6;
  if(s.code==='wolf_dash')p.x=clamp(p.x+p.face*3,-8,8);
  for(const q of r.team){
    const dist=(q.x-p.castX)*p.face;
    if(q===p || q.left || q.hp<=0 || now-q.seen>3000 || now<q.shield || dist<-.6 || dist>reach || Math.abs(p.y-q.y)>1.6)continue;
    const scale=1+.04*(p.pet.level-1)+.12*(s.level-1)+.15*(p.pet.evolutionStage-1);
    const hit=Math.min(Math.ceil(q.hp),Math.round(s.damage*scale*.52*(Math.random()<p.pet.crit?1.6:1)));
    q.hp=Math.max(0,q.hp-hit);
    p.damage+=hit;
    if(s.code==='wolf_fang')p.hp=Math.min(p.pet.maxHp,p.hp+hit*.2);
    if(['thorn_vine','wolf_howl'].includes(s.code))q.slow=now+1200;
    if(['plant_bite','dragon_echo'].includes(s.code))q.stun=now+550;
    if(q.hp===0){
      q.revive=now+3000;
      p.kills++;
      spawnDrop(r,q.x,q.y);
    }
  }
}

async function snapshot(r,p,now){
  if(r.closed){
    p.paid??=deposit(p.id,p.bag,p.points).catch(e=>{p.paid=null;throw e;});
    await p.paid;
  }
  return {room:r.id,done:!!r.closed,wait:Math.max(0,r.start-now)/1000,remaining:Math.max(0,r.end-Math.max(now,r.start))/1000,
    nodes:r.drops,points:p.points,place:p.place,loot:Object.entries(p.bag).map(([kind,count])=>({kind,count})),
    cooldown:p.next.map(t=>Math.max(0,t-now)/1000),
    players:r.team.filter(a=>!a.left).map(a=>({id:String(a.id),me:a===p,name:a.name,code:a.pet.code,x:a.x,y:a.y,face:a.face,
      hp:Math.ceil(a.hp),maxHp:a.pet.maxHp,mp:Math.floor(a.mp),kills:a.kills,damage:a.damage,seq:a.seq,cast:a.cast,
      castX:a.castX,castY:a.castY,castFace:a.castFace,online:now-a.seen<3000,revive:Math.max(0,a.revive-now)/1000,shield:now<a.shield}))};
}

router.post('/join',validate(z.object({rank:z.boolean()})),asyncHandler(async(req,res)=>{
  const id=req.user.id;
  const profile=await prisma.playerProfile.findUniqueOrThrow({where:{userId:id}});
  const up=await prisma.userPet.findFirst({where:{userId:id,id:profile.selectedUserPetId??0},include:{
    skills:true,pet:{include:{evolutions:true,skills:{include:{skill:true},orderBy:{slotIndex:'asc'}}}}}});
  if(!up)throw badRequest('NO_PET','Chọn thú trước khi vào trận.');
  const pet=await fighter(prisma,up);
  if(!req.body.rank){
    const monsters=await prisma.monster.findMany({where:{code:{in:vaults.map(v=>v.code)}}});
    const spawns=vaults.map((v,i)=>{
      const m=monsters.find(a=>a.code===v.code);
      return {...v,monsterCode:v.code,nameVi:m.nameVi,totalToSpawn:1,maxAlive:1,
        maxHp:Math.ceil(m.maxHp*(1.65+.04*v.level)),attackDamage:Math.ceil(m.attackDamage*(1.35+.025*v.level))};
    });
    const current=sessions.get(id);
    if(current?.p)current.p.left=true;
    const room=randomUUID();
    sessions.set(id,{room,expires:Date.now()+3600000,index:0,opened:Date.now(),claims:[]});
    return res.json({room,pet,spawns});
  }
  const now=Date.now(),previous=sessions.get(id);
  if(previous?.r && previous.r.end>now && !previous.p.left){
    advance(previous.r,now);
    previous.p.seen=now;
    return res.json({room:previous.r.id,pet:previous.p.pet,spawns:[]});
  }
  const r=roomFor(now);
  const x=[-5,5,-2,2,-7,7].find(x=>!r.team.some(a=>a.origin===x));
  const p={id,pet,name:profile.displayName,hp:pet.maxHp,mp:pet.maxMana,x,y:0,origin:x,face:x<0?1:-1,
    dx:0,dy:0,seen:now,tick:r.start,next:[0,0,0,0],stun:0,slow:0,shield:0,lock:0,seq:0,revive:0,kills:0,damage:0,bag:{}};
  r.team.push(p);
  sessions.set(id,{room:r.id,r,p,expires:r.end+120000});
  res.json({room:r.id,pet,spawns:[]});
}));

function session(req){
  const s=sessions.get(req.user.id);
  if(!s || s.room!==req.body.room || s.expires<Date.now() || s.p?.left)throw conflict('ENDED','Phiên đã hết hạn.');
  return s;
}

router.post('/chest',validate(z.object({room:z.string().uuid(),index:z.number().int().min(0).max(2),defeated:z.string()})),asyncHandler(async(req,res)=>{
  const s=session(req),i=req.body.index,v=vaults[i];
  if(s.r || i>s.index || req.body.defeated!==v.code)throw conflict('LOCKED','Chưa mở khóa rương.');
  if(!s.claims[i]){
    if(Date.now()-s.opened<1000)throw conflict('LOCKED','Hãy hạ quái canh giữ trước.');
    s.claims[i]=deposit(req.user.id,{[v.kind]:v.count}).then(()=>{s.index++;s.opened=Date.now();})
      .catch(e=>{s.claims[i]=null;throw e;});
  }
  await s.claims[i];
  res.json(v);
}));

const input=z.object({room:z.string().uuid(),dx:z.number().finite(),dy:z.number().finite(),cast:z.number().int().min(-1).max(3),leave:z.boolean().optional()});
router.post('/sync',validate(input),asyncHandler(async(req,res)=>{
  const {r,p}=session(req);
  if(!r)throw badRequest('MODE','Không phải phòng PvP.');
  const now=Date.now();
  advance(r,now);
  if(req.body.leave && !r.closed){
    p.left=true;
    if(now<r.start)r.team=r.team.filter(a=>a!==p);
    return res.json({left:true});
  }
  const {dx,dy,cast}=req.body,len=Math.max(1,Math.hypot(dx,dy));
  Object.assign(p,{dx:dx/len,dy:dy/len,seen:now});
  if(dx)p.face=Math.sign(dx);
  strike(r,p,cast,now);
  res.json(await snapshot(r,p,now));
}));

const consume=z.object({room:z.string().optional(),sessionId:z.coerce.bigint().optional(),itemCode:z.enum(['health_fruit','xp_crystal']),quantity:z.number().int().min(1).max(10)});
router.post('/consume',validate(consume),asyncHandler(async(req,res)=>{
  const {room,sessionId,itemCode,quantity}=req.body,userId=req.user.id;
  const s=room?session(req):null;
  if(!s && (!sessionId || !await prisma.gameSession.findFirst({where:{id:sessionId,userId,status:'playing'}})))
    throw conflict('ENDED','Không có trận đang chơi.');
  const hp=itemCode==='health_fruit',key=hp?'hp':'mp',amount=hp?30:40;
  const p=s?.p;
  if(p){
    const missing=p.pet[hp?'maxHp':'maxMana']-p[key];
    if(p.using || p.hp<=0 || Date.now()<s.r.start || Date.now()>=s.r.end || Date.now()<p.itemAt || quantity>Math.min(1,Math.ceil(missing/amount)))
      throw conflict('WAIT','Chưa thể dùng. PvP dùng 1 món mỗi 8 giây.');
    p.using=true;
  }
  try{
    const left=await prisma.$transaction(async tx=>{
      const item=await tx.item.findUniqueOrThrow({where:{code:itemCode,isActive:true}});
      await removeItem(tx,userId,item.id,quantity);
      return (await tx.userItem.findUnique({where:{userId_itemId:{userId,itemId:item.id}}}))?.quantity??0;
    });
    if(p){
      if(p.hp>0)p[key]=Math.min(p.pet[hp?'maxHp':'maxMana'],p[key]+amount*quantity);
      p.itemAt=Date.now()+8000;
    }
    res.json({left,restored:amount*quantity});
  }finally{if(p)p.using=false;}
}));

setInterval(()=>{
  const now=Date.now();
  for(const [id,r] of rooms)if(r.end+120000<now)rooms.delete(id);
  for(const [id,s] of sessions)if(s.expires<now)sessions.delete(id);
},30000).unref();

export default router;
