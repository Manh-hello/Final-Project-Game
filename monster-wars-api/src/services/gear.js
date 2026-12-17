export const gear = {
  starter_charm: { slot: 'Bùa', hp: 15 },
  frost_charm: { slot: 'Bùa', hp: 35 },
  forest_gem: { slot: 'Ngọc', mana: 30 },
  sand_boots: { slot: 'Giày', speed: 1 },
};

export function enhanced(code,level){
  const part=gear[code];
  if(!part)return null;
  if(part.speed)return {...part,speed:part.speed+level*.2};
  if(part.mana)return {...part,mana:part.mana+level*6};
  return {...part,hp:part.hp+level*5};
}

export async function bonuses(tx,userId) {
  const worn = await tx.userItem.findMany({
    where:{ userId, equipped:true, quantity:{gt:0}, item:{isActive:true,category:'equipment'} },
    include:{item:true},
  });
  const slots = new Set();
  const bonus = {hp:0,mana:0,speed:0};
  for (const {item,enhancement} of worn) {
    const part=enhanced(item.code,enhancement);
    if(!part || slots.has(part.slot)) continue;
    slots.add(part.slot);
    for(const key of Object.keys(bonus)) bonus[key]+=part[key]??0;
  }
  if(['frost_charm','forest_gem','sand_boots'].every(code=>worn.some(r=>r.item.code===code))){
    bonus.hp+=50;bonus.crit=.05;
  }
  return bonus;
}
