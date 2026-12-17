import { appearance } from './depth.js';
import { bonuses } from './gear.js';

// Seconds from input to the contact frame, active window and end of recovery.
const dragonTiming={
  dragon_attack:{windup:.16,active:.13,duration:.4},
  fire_breath:{windup:.16,active:.9,duration:1.16},
  fire_ball:{windup:.22,active:.8,duration:.5},
  dragon_echo:{windup:.18,active:.7,duration:.48}
};

const traits = {
  Dragon: { hp:1, damage:1.22, speed:0, heal:0, crit:.2 },
  FrostCub: {hp:1,damage:1.08,speed:0,heal:0,crit:.16},
  Wolf: { hp:1, damage:1, speed:1, heal:0, crit:.28 },
  CarnivorousPlant: { hp:1.4, damage:.68, speed:0, heal:.012, crit:.08 }
};

export function stats(up,bonus={}) {
  const t=traits[up.pet.code]??traits.Dragon;
  const mult=Number(up.pet.evolutions.find(e=>e.stage===up.evolutionStage)?.statMultiplier??1);
  return {
    maxHp:Math.round((up.pet.baseHp+up.pet.hpPerLevel*(up.level-1))*mult*t.hp)+(bonus.hp??0),
    maxMana:Math.round((up.pet.baseMana+up.pet.manaPerLevel*(up.level-1))*mult)+(bonus.mana??0),
    moveSpeed:Number(up.pet.moveSpeed)+t.speed+(bonus.speed??0),manaRegen:Number(up.pet.manaRegen)+(up.pet.code==='FrostCub'?2*(up.evolutionStage-1):0),
    statMultiplier:mult,passiveHeal:t.heal,crit:t.crit+(bonus.crit??0),damageMultiplier:t.damage
  };
}

export async function fighter(tx,up,ranked=false) {
  const s=stats(up,ranked?{}:await bonuses(tx,up.userId));
  const look=appearance(await tx.playerProfile.findUniqueOrThrow({where:{userId:up.userId}}));
  return {...look,element:up.pet.element,userPetId:String(up.id),code:up.pet.code,stageName:up.pet.evolutions.find(e=>e.stage===up.evolutionStage)?.nameVi,
    level:up.level,evolutionStage:up.evolutionStage,...s,speed:s.moveSpeed,regen:s.manaRegen,
    skills:up.pet.skills.map(({skill})=>({...skill,...dragonTiming[skill.code],damage:Math.round(skill.damage*s.damageMultiplier),
      level:Math.min(up.level,up.skills.find(x=>x.skillId===skill.id)?.level??1)}))};
}
