using System.Linq;
using Verse;
using AbilityUser;
using UnityEngine;

namespace JojoMod
{
    class Projectile_OraPunch : Projectile_AbilityBase
    {
        public override void Impact_Override(Thing hitThing)
        {
            base.Impact_Override(hitThing);
            if (hitThing != null)
            {
                var dinfo = new DamageInfo(def.projectile.damageDef, def.projectile.GetDamageAmount(1f),
                    def.projectile.GetArmorPenetration(1f), ExactRotation.eulerAngles.y,
                    launcher, weapon: equipmentDef);
                //Log.Message($"Projectile_Ability.Impact_Override({this}, {hitThing}) dinfo={dinfo}");
                hitThing.TakeDamage(dinfo);
            }
        }
    }
}
