import { roomFor,countdown,attackBoss,bossTurn } from '../services/arena.js';
import { modes,affinity,enemyStats } from '../services/depth.js';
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

async function deposit(id,loot,arena=null) {
  return prisma.$transaction(async tx=>{
    const credited={};
    if(arena){
      const old=await tx.rewardReceipt.findUnique({where:{userId_kind_key:{userId:id,kind:arena.kind,key:arena.key}}});
      if(old)return JSON.parse(old.payload).loot;
    }
    for(const [code,qty] of Object.entries(loot)){
      const item=await tx.item.findUniqueOrThrow({where:{code}});
      credited[code]=await addItem(tx,id,item.id,qty);
      await trackQuest(tx,id,'collect_item',credited[code],{refId:item.id});
    }
    if(arena)await tx.rewardReceipt.create({data:{userId:id,kind:arena.kind,key:arena.key,points:arena.points,createdAt:new Date(arena.ended),
      payload:JSON.stringify({...arena,loot:credited})}});
    return credited;
  });
}

function spawnDrop(r,x,y){
  if(r.mode!=='ranked'||r.team.filter(a=>!a.left&&r.clock-a.seen<3000).length<2 || r.drops.length>=6)return;
  const roll=Math.random();
  r.drops.push({id:++r.serial,x,y,kind:roll<.5?'health_fruit':roll<.85?'xp_crystal':'upgrade_stone'});
}
const clamp=(x,a,b)=>Math.max(a,Math.min(b,x));
function advance(r,now){
  if(now<r.start || r.closed)return;
  if(r.waiting){
    r.closed=true;
    for(const p of r.team){p.points=0;p.place=0;}
    return;
  }
  r.clock=now;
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
      Object.assign(p,{hp:p.pet.maxHp,mp:p.pet.maxMana,x:p.origin,y:0,vy:0,shield:end+1600});
      continue;
    }
    const speed=p.pet.speed*(end < p.slow ? .55 : 1);
    p.x=clamp(p.x+p.dx*move*speed,-8,8);
    if(p.pet.code==='Dragon')p.y=clamp(p.y+p.dy*move*speed,0,3.6);
    else if(dt>0){
      p.y=Math.max(0,p.y+p.vy*dt-13*dt*dt);
      p.vy=p.y===0?0:p.vy-26*dt;
    }
    p.mp=Math.min(p.pet.maxMana,p.mp+dt*p.pet.regen);
    p.hp=Math.min(p.pet.maxHp,p.hp+dt*p.pet.passiveHeal*p.pet.maxHp);
    for(const d of r.drops.slice()){
      if(Math.hypot(d.x-p.x,d.y-p.y)>.95)continue;
      r.drops.splice(r.drops.indexOf(d),1);
      p.bag[d.kind]=(p.bag[d.kind]||0)+1;
    }
  }
  for(const p of r.team){
    const c=p.pending;
    if(!c||end<c.at)continue;
    if(p.left||p.hp<=0){p.pending=null;continue;}
    if(c.s.speed>0){
      const start=p.x+p.castFace*1.15;
      p.castX=p.x;p.castY=p.y;
      r.shots.push({p,s:c.s,at:c.at,start,x:start,y:p.y,face:p.castFace,hit:c.hit});
      p.pending=null;
    }else{
      hitTargets(r,p,c.s,end,p.x,p.y,p.castFace,c.s.code==='fire_breath'?5:2.6,c.hit);
      if(end>=c.at+c.s.active*1000)p.pending=null;
    }
  }
  r.shots=r.shots.filter(b=>{
    const x=b.start+b.face*b.s.speed*Math.min(b.s.lifeTime,(end-b.at)/1000);
    if(b.p.left)return false;
    hitTargets(r,b.p,b.s,end,b.x,b.y,b.face,Math.abs(x-b.x)+.45,b.hit);
    b.x=x;
    return end<b.at+b.s.lifeTime*1000;
  });
  if(r.boss)bossTurn(r,end);
  if(end>=r.end){
    r.won=r.boss?.hp===0 && r.team.filter(a=>!a.left&&a.damage>0).length>=2;
    const ranked=r.mode==='ranked'&&r.team.filter(a=>a.damage>0).length>=2 && r.team.some(a=>a.kills>0);
    r.closed=true;
    for(const p of r.team){
      if(r.won&&p.damage>0&&!p.left)p.bag.upgrade_stone=2;
      p.place=r.boss?0:1+r.team.filter(a=>!a.left && (a.kills>p.kills || a.kills===p.kills && a.damage>p.damage)).length;
      p.points=ranked && p.kills>0 && !p.left ? Math.min(12,p.kills*3)+(p.place===1?10:2) : 0;
    }
  }
}

function strike(r,p,index,now){
  const s=p.pet.skills[index];
  if(!s || now<r.start || r.closed || p.hp<=0 || now<p.stun || now<p.lock || now<p.next[index] || p.mp<s.manaCost)return;
  if(s.code==='plant_heal' && p.hp>=p.pet.maxHp)return;
  p.mp-=s.manaCost;
  p.next[index]=now+1000*s.cooldown;
  p.castAt=now;
  p.lock=now+(s.duration??.28)*1000;
  p.shield=0;
  p.cast=index;
  p.seq++;
  p.castX=p.x;p.castY=p.y;p.castFace=p.face;
  if(s.windup){
    p.pending={s,at:now+s.windup*1000,hit:new Set()};
    return;
  }
  if(s.code==='plant_heal'){
    p.hp=Math.min(p.pet.maxHp,p.hp+p.pet.maxHp*(.3+.02*(s.level-1)));
    return;
  }
  if(s.speed>0){
    const start=p.x+p.face*1.15;
    r.shots.push({p,s,at:now,start,x:start,y:p.y,face:p.face,hit:new Set()});
    return;
  }
  const reach=s.code==='fire_breath'?5:s.code==='wolf_dash'?4:2.6;
  if(s.code==='wolf_dash')p.x=clamp(p.x+p.face*3,-8,8);
  hitTargets(r,p,s,now,p.castX,p.castY,p.castFace,reach,new Set());
}

function hitTargets(r,p,s,now,x,y,face,reach,seen){
  if(r.boss)return attackBoss(r,p,s,now,x,y,face,reach,seen);
  for(const q of r.team){
    const dist=(q.x-x)*face;
    if(q===p || q.left || q.hp<=0 || now-q.seen>3000 || now<q.shield || dist<-.6 || dist>reach || Math.abs(y-q.y)>1.6 || seen.has(q))continue;
    seen.add(q);
    const scale=1+.04*(p.pet.level-1)+.12*(s.level-1)+.15*(p.pet.evolutionStage-1);
    const hit=Math.min(Math.ceil(q.hp),Math.round(s.damage*scale*.52*affinity(p.pet.element,q.pet.element)*(Math.random()<p.pet.crit?1.6:1)));
    q.hp=Math.max(0,q.hp-hit);
    p.damage+=hit;
    if(s.code==='wolf_fang')p.hp=Math.min(p.pet.maxHp,p.hp+hit*.2);
    if(['thorn_vine','wolf_howl','ice_wave','ice_bite'].includes(s.code))q.slow=now+1200;
    if(['plant_bite','dragon_echo','ice_roar'].includes(s.code))q.stun=now+550;
    if(q.hp===0){
      q.revive=now+3000;
      p.kills++;
      spawnDrop(r,q.x,q.y);
    }
  }
}

function settle(r,p){
  if(r.waiting||r.team.length<2){
    p.credited={};
    return p.paid??=Promise.resolve(p.credited);
  }
  return p.paid??=deposit(p.id,p.bag,{key:r.id,kind:r.mode==='ranked'?'arena':r.mode,ended:r.end,
    points:p.points,place:p.place,kills:p.kills,damage:p.damage,won:!!r.won,players:r.team.length})
    .then(loot=>{p.credited=loot;return loot;}).catch(e=>{p.paid=null;throw e;});
}

async function snapshot(r,p,now){
  if(r.closed)await settle(r,p);
  return {room:r.id,mode:r.mode,invite:r.invite,waiting:r.waiting,boss:r.boss,won:!!r.won,done:!!r.closed,wait:Math.max(0,r.start-now)/1000,remaining:Math.max(0,r.end-Math.max(now,r.start))/1000,
    nodes:r.drops,points:p.points,place:p.place,loot:Object.entries(p.credited??p.bag).map(([kind,count])=>({kind,count})),
    cooldown:p.next.map(t=>Math.max(0,t-now)/1000),
    players:r.team.filter(a=>!a.left).map(a=>({id:String(a.id),me:a===p,name:a.name,skin:a.pet.skin,title:a.pet.title,code:a.pet.code,x:a.x,y:a.y,face:a.face,
      hp:Math.ceil(a.hp),maxHp:a.pet.maxHp,mp:Math.floor(a.mp),maxMp:a.pet.maxMana,kills:a.kills,damage:a.damage,seq:a.seq,cast:a.cast,
      castAge:a.seq?(now-a.castAt)/1000:0,windup:a.pet.skills[a.cast]?.windup,
      duration:a.pet.skills[a.cast]?.duration,active:a.pet.skills[a.cast]?.active,
      shotSpeed:Number(a.pet.skills[a.cast]?.speed??0),shotLife:Number(a.pet.skills[a.cast]?.lifeTime??0),castX:a.castX,castY:a.castY,castFace:a.castFace,online:now-a.seen<3000,revive:Math.max(0,a.revive-now)/1000,shield:now<a.shield}))};
}

router.post('/join',validate(z.object({rank:z.boolean(),mode:z.enum(['ranked','private','coop']).default('ranked'),
  invite:z.string().regex(/^([1-9][0-9]{5})?$/).optional(),create:z.boolean().optional(),difficulty:z.number().int().min(0).max(2).default(0)})),asyncHandler(async(req,res)=>{
  const id=req.user.id;
  const profile=await prisma.playerProfile.findUniqueOrThrow({where:{userId:id}});
  const up=await prisma.userPet.findFirst({where:{userId:id,id:profile.selectedUserPetId??0},include:{
    skills:true,pet:{include:{evolutions:true,skills:{include:{skill:true},orderBy:{slotIndex:'asc'}}}}}});
  if(!up)throw badRequest('NO_PET','Chọn thú trước khi vào trận.');
  const pet=await fighter(prisma,req.body.rank?{...up,level:1,evolutionStage:1,skills:[]}:up,req.body.rank);
  if(!req.body.rank){
    const difficulty=req.body.difficulty;
    const monsters=await prisma.monster.findMany({where:{code:{in:vaults.map(v=>v.code)}}});
    const spawns=vaults.map((v,i)=>{
      const m=monsters.find(a=>a.code===v.code);
      const stats=enemyStats(m,pet.element,difficulty);
      return {...v,...stats,count:Math.round(v.count*modes[difficulty].reward),monsterCode:v.code,nameVi:m.nameVi,totalToSpawn:1,maxAlive:1,
        maxHp:Math.ceil(stats.maxHp*(1.65+.04*v.level)),attackDamage:Math.ceil(stats.attackDamage*(1.35+.025*v.level))};
    });
    const current=sessions.get(id);
    if(current?.p && !current.p.left && !current.r.closed && Date.now()<current.r.end)
      throw conflict('IN_ROOM','Hãy rời đấu trường trước.');
    const room=randomUUID();
    sessions.set(id,{room,spawns,expires:Date.now()+3600000,index:0,opened:Date.now(),claims:[]});
    return res.json({room,pet,spawns});
  }
  const now=Date.now(),previous=sessions.get(id);
  if(previous?.r && !previous.r.closed && previous.r.end>now && !previous.p.left){
    advance(previous.r,now);
    previous.p.seen=now;
    return res.json({room:previous.r.id,pet:previous.p.pet,spawns:[]});
  }
  const {mode,invite,create}=req.body;
  if(mode==='private'&&!invite&&!create)throw badRequest('INVITE','Cần mã phòng.');
  if(create&&mode==='ranked')throw badRequest('MODE','Phòng riêng không tính hạng.');
  const r=roomFor(rooms,now,mode,invite,create);
  const x=[-5,5,-2,2,-7,7].find(x=>!r.team.some(a=>a.origin===x));
  const p={id,pet,name:profile.displayName,hp:pet.maxHp,mp:pet.maxMana,x,y:0,origin:x,face:x<0?1:-1,
    dx:0,dy:0,vy:0,seen:now,tick:r.start,next:[0,0,0,0],stun:0,slow:0,shield:0,lock:0,seq:0,revive:0,kills:0,damage:0,bag:{}};
  r.team.push(p);
  countdown(r,now);
  sessions.set(id,{room:r.id,r,p,expires:now+600000});
  res.json({room:r.id,pet,spawns:[]});
}));

function session(req){
  const s=sessions.get(req.user.id);
  if(!s || s.room!==req.body.room || (s.r?s.r.end+120000:s.expires)<Date.now() || s.p?.left)throw conflict('ENDED','Phiên đã hết hạn.');
  return s;
}

router.post('/chest',validate(z.object({room:z.string().uuid(),index:z.number().int().min(0).max(2),defeated:z.string()})),asyncHandler(async(req,res)=>{
  const s=session(req),i=req.body.index,v=s.spawns?.[i];
  if(s.r || i>s.index || req.body.defeated!==v.code)throw conflict('LOCKED','Chưa mở khóa rương.');
  if(!s.claims[i]){
    if(Date.now()-s.opened<1000)throw conflict('LOCKED','Hãy hạ quái canh giữ trước.');
    s.claims[i]=deposit(req.user.id,{[v.kind]:v.count}).then(loot=>{s.index++;s.opened=Date.now();return loot;})
      .catch(e=>{s.claims[i]=null;throw e;});
  }
  const loot=await s.claims[i];
  res.json({...v,count:loot[v.kind]});
}));

export const input=z.object({stamp:z.number().finite().optional(),room:z.string().uuid(),dx:z.number().finite(),dy:z.number().finite(),cast:z.number().int().min(-1).max(3),leave:z.boolean().optional()});
export function arenaInput(req){
  const {r,p}=session(req);
  if(!r)throw badRequest('MODE','Không phải phòng PvP.');
  const now=Date.now();
  advance(r,now);
  if(req.body.leave && !r.closed){
    p.left=true;
    if(now<r.start){
      r.team=r.team.filter(a=>a!==p);
      if(r.team.length)countdown(r,now);else rooms.delete(r.id);
    }
    return null;
  }
  const {dx,dy,cast}=req.body,len=Math.max(1,Math.hypot(dx,dy));
  if(p.pet.code!=='Dragon'&&dy>0&&p.dy<=0&&p.y===0&&p.hp>0&&now>=r.start&&now>=p.stun)p.vy=13.4;
  Object.assign(p,{dx:p.pet.code==='Dragon'?dx/len:clamp(dx,-1,1),dy:dy/len,seen:now});
  if(dx)p.face=Math.sign(dx);
  strike(r,p,cast,now);
  if(now>=r.end)advance(r,now);
  return {r,p};
}

export function arenaFrame(r,p,now){
  advance(r,now);
  return snapshot(r,p,now);
}

// Retain compatibility with older builds and the one-shot HTTP leave request.
router.post('/sync',validate(input),asyncHandler(async(req,res)=>{
  const pair=arenaInput(req);
  res.json(pair ? await snapshot(pair.r,pair.p,Date.now()) : {left:true});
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
    if(s.r.closed || p.using || p.hp<=0 || Date.now()<s.r.start || Date.now()>=s.r.end || Date.now()<p.itemAt || quantity>Math.min(1,Math.ceil(missing/amount)))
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
  for(const [id,r] of rooms){
    if(now<r.start && !r.waiting){
      const online=r.team.filter(a=>!a.left&&now-a.seen<15000);
      if(online.length!==r.team.length){
        for(const a of r.team)if(!online.includes(a))a.left=true;
        r.team=online;
        if(!online.length){rooms.delete(id);continue;}
        countdown(r,now);
      }
    }
    if(now<r.end)continue;
    advance(r,now);
    for(const p of r.team)if(!p.left&&!p.paid)settle(r,p).catch(e=>console.error('Arena settlement',r.id,e.message));
    if(r.end+120000<now && r.team.every(p=>p.left||p.credited))rooms.delete(id);
  }
  for(const [id,s] of sessions)if((s.r?s.r.end+120000:s.expires)<now)sessions.delete(id);
},1000).unref();

export default router;
