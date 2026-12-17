import WebSocket from 'ws';
import {once} from 'node:events';
import {attachArena} from '../src/arenaSocket.js';
import {season} from '../src/services/arena.js';
import 'dotenv/config';
import {prisma as p} from '../src/db.js';
import {createApp} from '../src/app.js';
import {randomUUID} from 'node:crypto';
import assert from 'node:assert/strict';
// Integration test for a local development database. Uses only temporary players.
if(process.env.MW_TEST_LOCAL!=='1'||!['127.0.0.1','localhost'].includes(new URL(process.env.DATABASE_URL).hostname))
  throw Error('Requires a local development database and MW_TEST_LOCAL=1');
const server=createApp().listen(0,'127.0.0.1');
await new Promise(ok=>server.once('listening',ok));
const sockets=attachArena(server);
async function peer(token,room){
 const ws=new WebSocket('ws://127.0.0.1:'+server.address().port+'/api/zones/ws',{headers:{Authorization:'Bearer '+token}});
 await once(ws,'open',{signal:AbortSignal.timeout(4000)});
 ws.send(JSON.stringify({room,dx:0,dy:0,cast:-1}));
 return ws;
}
async function receive(ws){
 const [raw]=await once(ws,'message',{signal:AbortSignal.timeout(4000)});
 return JSON.parse(raw.toString());
}
const ids=[],clock=Date.now;
let fake=clock();
async function call(token,path,body,status,method=body?'POST':'GET'){
 const r=await fetch('http://127.0.0.1:'+server.address().port+'/api/'+path,{method,headers:{'content-type':'application/json',Authorization:'Bearer '+token},body:JSON.stringify(body)});
 const v=await r.json();if(status?r.status!==status:!r.ok)throw Error(path+' '+r.status+' '+JSON.stringify(v.error));
 return v;
}
try{
 for(let i=0;i<2;i++){
 const username='rtqa'+randomUUID().slice(0,8),email=username+'@example.invalid';
 const {user,accessToken}=await call('','auth/register',{username,email,password:randomUUID(),starterPetCode:'Dragon'});
 ids.push({id:user.id,email,username,accessToken});
 }
 const [a,b]=ids.map(u=>u.accessToken);
 await assert.rejects(peer('invalid',''),/401/);
 const {room}=await call(a,'zones/join',{rank:true,mode:'private',create:true});
 const first=await peer(a,room);
 const {invite}=await receive(first);
 assert.equal((await call(b,'zones/join',{rank:true,mode:'private',invite})).room,room);
 const second=await peer(b,room);
 assert.equal((await receive(second)).players.length,2);
 const others=(await receive(first)).players.filter(x=>!x.me&&x.online);
 assert.equal(others.length,1);
 assert.ok(others[0].maxHp>0 && others[0].maxMp>0);
 assert.equal(others[0].hp,others[0].maxHp);
 assert.equal(others[0].mp,others[0].maxMp);
 second.terminate();
 const again=await peer(b,room);
 assert.equal((await receive(again)).room,room);
 first.terminate();again.terminate();
 for(const t of [a,b])await call(t,'zones/sync',{room,dx:0,dy:0,cast:-1,leave:true});
 console.log('PASS: WS auth, two players, push without polling, reconnect, leave');
 const q=await call(a,'quests'); console.log(q.quests.map(q=>q.title),q.activity.day);
 const claim={kind:'daily',key:q.activity.day};
 const outcomes=await Promise.allSettled([call(a,'quests/activity',claim),call(a,'quests/activity',claim)]);
 assert.equal(outcomes.filter(r=>r.status==='fulfilled').length,1);
 await call(a,'quests/activity',claim,409);
 assert.equal((await call(a,'shop')).offers.filter(o=>o.sale).length,1);
 const mapId=(await call(a,'maps')).maps[0].id;
 for(let i=0;i<2;i++){
 const s=await call(a,'sessions/start',{mapId});
 const result=await call(a,'sessions/'+s.sessionId+'/finish',{result:'win',kills:Object.fromEntries(s.spawns.map(m=>[m.monsterCode,m.totalToSpawn]))});
 console.log('EXP',result.session.expGained);assert.equal(result.session.expGained,i?149:299);
 }
 // Weekly participation, minimum community wins, and duplicate claims.
 const weeklyMap=q.activity.map;
 const maps=(await call(a,'maps')).maps;
 for(let n=2;n<=3;n++){
   const s=await call(a,'sessions/start',{mapId:maps[n-1].id});
   await call(a,'sessions/'+s.sessionId+'/finish',{result:'win',kills:Object.fromEntries(s.spawns.map(m=>[m.monsterCode,m.totalToSpawn]))});
 }
 for(let i=0;i<4;i++){
   const s=await call(a,'sessions/start',{mapId:maps[weeklyMap-1].id});
   await call(a,'sessions/'+s.sessionId+'/finish',{result:'win',kills:Object.fromEntries(s.spawns.map(m=>[m.monsterCode,m.totalToSpawn]))});
 }
 const raid={kind:'raid',key:q.activity.week};
 await call(b,'quests/activity',raid,409);
 await call(a,'quests/activity',raid);
 await call(a,'quests/activity',raid,409);
 console.log('Weekly boss OK');
 const put=(t,path,data,status)=>call(t,path,data,status,'PUT');
 const style={skin:1,auraStyle:1,titleStyle:1};
 await put(b,'pets/appearance',style,400);
 await put(a,'pets/appearance',style);
 const pets=(await call(a,'pets')).pets;
 assert.equal(pets.length,4);
 assert.equal(pets.find(o=>o.code==='FrostCub').skills.length,4);
 const base=(await call(a,'sessions/start',{mapId})).pet;
 assert.equal(base.skin,1);
 for(const itemCode of ['forest_gem','sand_boots','frost_charm'])
   await put(a,'inventory/equipment',{itemCode,equipped:true});
 const order={itemCode:'frost_charm',level:0};
 const wallet=()=>p.playerProfile.findUniqueOrThrow({where:{userId:ids[0].id}});
 const beforeCost=(await wallet()).gold;
 await call(a,'inventory/enhance',order);
 await call(a,'inventory/enhance',order,400);
 assert.equal((await wallet()).gold,beforeCost-150n);
 await p.userItem.updateMany({where:{userId:ids[0].id,item:{code:'upgrade_stone'}},data:{quantity:1}});
 await call(a,'inventory/enhance',{...order,level:1},400);
 assert.equal((await wallet()).gold,beforeCost-150n);
 const games=[];
 for(const difficulty of [0,1,2]){
   const s=await call(a,'sessions/start',{mapId,difficulty});
   if(!difficulty)assert.equal(s.pet.maxHp,base.maxHp+90);
   assert.equal(s.pet.crit,base.crit+.05);
   assert.equal(s.spawns.find(m=>m.monsterCode==='Treant').affinity,1.25);
   const result=await call(a,'sessions/'+s.sessionId+'/finish',{result:'win',kills:Object.fromEntries(s.spawns.map(m=>[m.monsterCode,m.totalToSpawn]))});
   assert.equal(result.session.expGained,Math.round(149*[1,1.5,2.25][difficulty]));
   games.push(s.spawns[0].maxHp);
 }
 assert.ok(games[2]>games[1]&&games[1]>games[0]);
 console.log('Difficulty, unlock, style, elements, set, enhancement OK');
 // Full stack, max-level XP, and repeated chest response.
 const userId=ids[1].id;
 const pet=await p.userPet.findFirstOrThrow({where:{userId}});
 await p.userPet.update({where:{id:pet.id},data:{level:100}});
 const xp={itemCode:'xp_crystal',quantity:1,userPetId:String(pet.id)};
 const before=await p.userItem.findFirstOrThrow({where:{userId,item:{code:xp.itemCode}}});
 await call(b,'inventory/use',xp,400);
 assert.equal((await p.userItem.findFirstOrThrow({where:{userId,itemId:before.itemId}})).quantity,before.quantity);
 const fruit=await p.item.findUniqueOrThrow({where:{code:'health_fruit'}});
 await p.userItem.updateMany({where:{userId,itemId:fruit.id},data:{quantity:fruit.maxStack-1}});
 const v=await call(b,'zones/join',{rank:false});
 fake=clock()+1500;Date.now=()=>fake;
 const chest={index:0,room:v.room,defeated:'Mushroom'};
 assert.equal((await call(b,'zones/chest',chest)).count,1);
 assert.equal((await call(b,'zones/chest',chest)).count,1);
 assert.equal((await p.userItem.findFirstOrThrow({where:{userId,itemId:fruit.id}})).quantity,fruit.maxStack);
 Date.now=clock;
 // Two players, delayed projectiles and no final sync before settlement.
 const ra=await call(a,'zones/join',{rank:true}),rb=await call(b,'zones/join',{rank:true});
 assert.equal(ra.room,rb.room);assert.equal(ra.pet.level,1);assert.equal(rb.pet.level,1);
 fake=clock()+10010;Date.now=()=>fake;
 const sync=(token,dx,cast=-1)=>call(token,'zones/sync',{room:ra.room,dx,dy:0,cast});
 await sync(a,1);await sync(b,-1);
 fake+=250;await sync(a,0,2);
 assert.equal((await sync(b,0)).players[1].hp,120);
 fake+=180;assert.equal((await sync(b,0)).players[1].hp,120);
 fake+=630;assert.ok((await sync(b,-1)).players[1].hp<120);
 await sync(a,1);fake+=400;
 await sync(b,0,0);for(let i=0;i<7;i++){fake+=500;await sync(a,0,0);await sync(b,0)}
 fake+=90000;
 await new Promise(ok=>setTimeout(ok,1700));
 const rank=await call(a,'maps/pvp');console.log(rank.last);assert.ok(rank.last.points>0);
 await sync(a,0);await sync(a,0);
 assert.equal(await p.rewardReceipt.count({where:{kind:'arena',key:ra.room}}),2);
 // The same player can join a friend without affecting seasonal points.
 Date.now=clock;
 const wolf=pets.find(pet=>pet.code==='Wolf');
 assert.equal(wolf.level,1);
 const skillPath='pets/'+wolf.id+'/skills/'+wolf.skills[0].skillId+'/upgrade';
 await call(a,skillPath,{},400);
 await put(a,'pets/selected',{userPetId:wolf.id});
 const host=await call(a,'zones/join',{rank:true,mode:'private',create:true});
 const input=(token,room,dx=0,dy=0,cast=-1)=>call(token,'zones/sync',{room,dx,dy,cast});
 const lobby=await input(a,host.room);
 assert.match(lobby.invite,/^[1-9][0-9]{5}$/);
 assert.equal(lobby.waiting,true);
 await call(b,'zones/join',{rank:true,invite:'000000'},400);
 const guest=await call(b,'zones/join',{rank:true,invite:lobby.invite});
 assert.equal(guest.room,host.room);
 fake=clock()+10010;Date.now=()=>fake;
 await input(a,host.room,0,1);await input(b,host.room,0,1);
 fake+=400;
 const jump=await input(a,host.room,0,1);
 assert.ok(jump.players[0].y>2);
 fake+=900;
 const land=await input(a,host.room,0,1);
 assert.equal(land.players[0].y,0);assert.ok(land.players[1].y>1);
 fake+=80000;
 assert.equal((await input(a,host.room)).points,0);await input(b,host.room);
 const coop=await call(a,'zones/join',{rank:true,mode:'coop'});
 const other=await call(b,'zones/join',{rank:true,mode:'coop'});
 assert.equal(coop.room,other.room);
 fake+=10010;
 await input(a,coop.room,1);await input(b,coop.room,-1);
 fake+=390;
 let state;
 for(let i=0;i<70;i++){
   state=await input(a,coop.room,0,0,0);
   const second=await input(b,coop.room,0,0,0);
   if(state.done||second.done)break;
   fake+=510;
 }
 for(const t of [a,b]){
   const result=await input(t,coop.room);
   assert.ok(result.done&&result.won);
   assert.equal(result.points,0);
   assert.equal(result.loot.find(l=>l.kind==='upgrade_stone').count,2);
   await input(t,coop.room);
 }
 assert.equal(await p.rewardReceipt.count({where:{kind:'coop',key:coop.room}}),2);
 const ledger=await call(a,'maps/pvp');
 assert.equal(ledger.myPoints,rank.last.points);
 assert.ok(ledger.history.some(h=>h.kind==='private')&&ledger.history.some(h=>h.kind==='coop'));
 assert.equal((await call(a,'maps/pvp?offset=1')).myPoints,0);
 const boundary=season(clock()).range.lt.getTime();
 assert.equal(season(boundary-1).label,season(boundary,1).label);
 assert.notEqual(season(boundary-1).label,season(boundary).label);
 console.log('PASS: level gate, jump, flight, private match, boss rewards and monthly seasons');
}finally{
 Date.now=clock;sockets.close();server.close();
 for(const {id,username,email} of ids)console.log('cleanup',await p.user.deleteMany({where:{id,email,username}}));
 await p.$disconnect();
}
