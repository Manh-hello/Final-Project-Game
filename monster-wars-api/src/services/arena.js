import { randomInt,randomUUID } from 'node:crypto';
import { conflict } from '../utils/httpError.js';
import { config } from '../config.js';

export function season(at=Date.now(),monthsAgo=0){
  const shift=config.tzOffsetMinutes*60000;
  const local=new Date(at+shift);
  const y=local.getUTCFullYear(),m=local.getUTCMonth()-monthsAgo;
  const start=Date.UTC(y,m,1);
  return {label:new Date(start).toISOString().slice(0,7),
    range:{gte:new Date(start-shift),lt:new Date(Date.UTC(y,m+1,1)-shift)}};
}

export function roomFor(rooms,now,mode,invite,create){
  const available=r=>!r.closed&&now<r.start&&r.team.length<6&&r.team.some(p=>!p.left&&now-p.seen<10000);
  const list=[...rooms.values()];
  if(invite){
    const room=list.find(r=>r.invite===invite&&available(r));
    if(!room)throw conflict('NO_ROOM','Mã sai, phòng đầy hoặc trận đã bắt đầu.');
    return room;
  }
  if(!create){
    const open=list.find(r=>!r.invite&&r.mode===mode&&available(r));
    if(open)return open;
  }
  let code='';
  if(create){
    do{code=String(randomInt(100000,1000000));}while(list.some(r=>r.invite===code));
  }
  const r={id:randomUUID(),mode,invite:code,start:now+120000,end:now+120000,
    team:[],shots:[],drops:[],serial:0,dropAt:Infinity,waiting:true};
  rooms.set(r.id,r);
  return r;
}

export function countdown(r,now){
  if(r.team.length<2){
    r.waiting=true;r.start=r.end=now+120000;
  }else if(r.waiting){
    r.waiting=false;
    r.start=now+10000;r.end=r.start+75000;r.dropAt=r.start+5000;
  }
  for(const p of r.team)p.tick=r.start;
  if(r.mode==='coop'){
    const maxHp=650*Math.max(2,r.team.length);
    r.boss={hp:maxHp,maxHp,x:0,y:0,next:r.start+3000,warning:false,impact:0,target:0,turn:0};
  }
}

export function attackBoss(r,p,s,now,x,y,face,reach,seen){
  const b=r.boss;
  if(!b.hp||seen.has(b)||Math.abs(y)>2.4||(b.x-x)*face< -1.1||(b.x-x)*face>reach+.65)return;
  seen.add(b);
  const amount=Math.min(b.hp,Math.round(s.damage*(Math.random()<p.pet.crit?1.6:1)));
  p.damage+=amount;b.hp-=amount;
  if(s.code==='wolf_fang')p.hp=Math.min(p.pet.maxHp,p.hp+amount*.2);
  if(!b.hp)r.end=now;
}

export function bossTurn(r,now){
  const b=r.boss;
  if(!b.hp)return;
  const players=r.team.filter(p=>!p.left&&p.hp>0&&now-p.seen<=3000&&now>=p.shield);
  if(b.warning&&now>=b.impact){
    for(const p of players){
      if(Math.abs(p.x-b.target)>2.3||Math.abs(p.y-b.height)>1.5)continue;
      p.hp=Math.max(0,p.hp-(b.hp<=b.maxHp/2?48:32));
      if(!p.hp)p.revive=now+3000;
    }
    b.warning=false;b.next=now+(b.hp<=b.maxHp/2?1100:2000);
  }else if(!b.warning&&now>=b.next&&players.length){
    const target=players[b.turn++%players.length];
    b.target=target.x;b.height=target.y;b.warning=true;b.impact=now+1050;
  }
}
