import { bonuses } from './gear.js';

const traits = {
  Dragon: { hp:1, damage:1.22, speed:0, heal:0, crit:.2 },
  Wolf: { hp:1, damage:1, speed:1, heal:0, crit:.28 },
  CarnivorousPlant: { hp:1.4, damage:.68, speed:0, heal:.012, crit:.08 }
};

export function stats(up,bonus={}) {
  const t=traits[up.pet.code]??traits.Dragon;
  const mult=Number(up.pet.evolutions.find(e=>e.stage===up.evolutionStage)?.statMultiplier??1);
  return {
    maxHp:Math.round((up.pet.baseHp+up.pet.hpPerLevel*(up.level-1))*mult*t.hp)+(bonus.hp??0),
    maxMana:Math.round((up.pet.baseMana+up.pet.manaPerLevel*(up.level-1))*mult)+(bonus.mana??0),
    moveSpeed:Number(up.pet.moveSpeed)+t.speed+(bonus.speed??0),manaRegen:Number(up.pet.manaRegen),
    statMultiplier:mult,passiveHeal:t.heal,crit:t.crit,damageMultiplier:t.damage
  };
}

export async function fighter(tx,up) {
  const s=stats(up,await bonuses(tx,up.userId));
  return {userPetId:String(up.id),code:up.pet.code,stageName:up.pet.evolutions.find(e=>e.stage===up.evolutionStage)?.nameVi,
    level:up.level,evolutionStage:up.evolutionStage,...s,speed:s.moveSpeed,regen:s.manaRegen,
    skills:up.pet.skills.map(({skill})=>({...skill,damage:Math.round(skill.damage*s.damageMultiplier),
      level:up.skills.find(x=>x.skillId===skill.id)?.level??1}))};
}
