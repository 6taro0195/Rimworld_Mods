using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using Verse;
using UnityEngine;

namespace JojoMod
{
	public class DamageWorker_StandPush : DamageWorker
	{
        private Pawn caster;
        public Pawn Caster
        {
            get
            {
                return caster;
            }
            set
            {
                caster = value;
            }
        }

        public override DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            DamageResult result = new DamageWorker.DamageResult();
            result.totalDamageDealt = 0f;

            this.Caster = (dinfo.Instigator as Pawn);

            ApprenticeEffect(victim);

            return result;
        }

        public Vector3 PushResult(Thing thingToPush, int pushDist, out bool collision)
        {
            Vector3 vector = GenThing.TrueCenter(thingToPush);
            Vector3 result = vector;
            bool flag = false;
            for (int i = 1; i <= pushDist; i++)
            {
                int num = i;
                int num2 = i;
                if (vector.x < GenThing.TrueCenter(Caster).x)
                {
                    num = -num;
                }
                if (vector.z < GenThing.TrueCenter(Caster).z)
                {
                    num2 = -num2;
                }
                Vector3 vector2 = new Vector3(vector.x + (float)num, 0f, vector.z + (float)num2);
                if (GenGrid.Standable(IntVec3Utility.ToIntVec3(vector2), Caster.Map))
                {
                    result = vector2;
                }
                else if (thingToPush is Pawn)
                {
                    flag = true;
                    break;
                }
            }
            collision = flag;
            return result;
        }

        public void PushEffect(Thing target, int distance, bool damageOnCollision = false)
        {
            if (target != null)
            {
                Pawn pawn = target as Pawn;
                if (pawn != null)
                {
                    bool flag;
                    Vector3 vector = this.PushResult(target, distance, out flag);

                    FlyingObject flyingObject = (FlyingObject)GenSpawn.Spawn(ThingDef.Named("Jojo_FlyingObject"), target.Position, target.Map, 0);
                    if (flag & damageOnCollision)
                    {
                        flyingObject.Launch(Caster, new LocalTargetInfo(IntVec3Utility.ToIntVec3(vector)), target, new DamageInfo?(new DamageInfo(DamageDefOf.Blunt, (float)Rand.Range(8, 10), 0f, -1f, null, null, null, 0, null, true, true)));
                        return;
                    }
                    flyingObject.Launch(Caster, new LocalTargetInfo(IntVec3Utility.ToIntVec3(vector)), target);
                    return;
                }
            }
        }

        public void ApprenticeEffect(Thing target)
        {
            PushEffect(target, 8, true);
        }

    }
}
