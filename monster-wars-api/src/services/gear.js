export const gear = {
  starter_charm: { slot: 'Bùa', hp: 15 },
  frost_charm: { slot: 'Bùa', hp: 35 },
  forest_gem: { slot: 'Ngọc', mana: 30 },
  sand_boots: { slot: 'Giày', speed: 1 },
};

export async function bonuses(tx,userId) {
  const worn = await tx.userItem.findMany({
    where:{ userId, equipped:true, quantity:{gt:0}, item:{isActive:true,category:'equipment'} },
    include:{item:true},
  });
  const slots = new Set();
  const bonus = {hp:0,mana:0,speed:0};
  for (const {item} of worn) {
    const part=gear[item.code];
    if(!part || slots.has(part.slot)) continue;
    slots.add(part.slot);
    for(const key of Object.keys(bonus)) bonus[key]+=part[key]??0;
  }
  return bonus;
}
