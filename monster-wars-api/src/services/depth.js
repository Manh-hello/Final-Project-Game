export const modes=[
  {hp:1,attack:1,reward:1},
  {hp:1.5,attack:1.3,reward:1.5},
  {hp:2.2,attack:1.7,reward:2.25}
];
const cycle={fire:'plant',plant:'wind',wind:'ice',ice:'fire'};
export function affinity(source,target){
  return cycle[source]===target?1.25:cycle[target]===source?.85:1;
}
export function enemyStats(monster,element,difficulty){
  const target={Mushroom:'plant',Toad:'wind',Treant:'plant',Scorpion:'fire',Cobra:'plant',Emperor:'fire',
    Cub:'ice',Wraith:'wind',Golem:'ice'}[monster.code];
  const mode=modes[difficulty];
  return {element:target,affinity:affinity(element,target),maxHp:Math.ceil(monster.maxHp*mode.hp),
    attackDamage:Math.ceil(monster.attackDamage*mode.attack)};
}
export function appearance(profile){
  const {skin,auraStyle,titleStyle,totalWins}=profile;
  return {skin,auraStyle,titleStyle,totalWins,title:['','Thợ săn','Chinh phục'][titleStyle],
    unlocked:totalWins>=10?2:totalWins>=1?1:0};
}
