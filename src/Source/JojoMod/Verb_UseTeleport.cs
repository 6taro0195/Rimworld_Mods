using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using AbilityUser;
using Verse;
using UnityEngine;
using Verse.Sound;

namespace JojoMod
{
    public class Verb_UseTeleport : Verb_UseAbility
    {

        bool validTarg;
        public override bool CanHitTargetFrom(IntVec3 root, LocalTargetInfo targ)
        {
            if (targ.Thing != null && targ.Thing == this.caster)
            {
                return this.verbProps.targetParams.canTargetSelf;
            }
            if (targ.IsValid && targ.CenterVector3.InBounds(base.CasterPawn.Map) && !targ.Cell.Fogged(base.CasterPawn.Map) && targ.Cell.Walkable(base.CasterPawn.Map))
            {
                if ((root - targ.Cell).LengthHorizontal < this.verbProps.range)
                {
                    ShootLine shootLine;
                    validTarg = this.TryFindShootLineFromTo(root, targ, out shootLine);
                }
                else
                {
                    validTarg = false;
                }
            }
            else
            {
                validTarg = false;
            }
            return validTarg;

        }
        //Effect when the time stop ability is activated
        protected override bool TryCastShot()
        {

            bool flag = false;
            bool flag2 = false;

            if (this.currentTarget != null && base.CasterPawn != null)
            {
                Vector3 vector = this.currentTarget.CenterVector3;
                flag = this.currentTarget.Cell.IsValid;
                flag2 = vector.InBounds(base.CasterPawn.Map);
            }

            if (flag)
            {
                Pawn p = this.CasterPawn;
                Map map = this.CasterPawn.Map;
                IntVec3 cell = this.CasterPawn.Position;
                bool draftFlag = this.CasterPawn.Drafted;

                try
                {

                    Vector3 vec = p.DrawPos;

                    Mote mote = (Mote)ThingMaker.MakeThing(JojoDefOf.TimeTeleportEffect);
                    mote.Scale = Rand.Range(500f, 500f);
                    mote.exactPosition = vec;
                    GenSpawn.Spawn(mote, p.Position, p.Map);


                    SoundInfo info = SoundInfo.InMap(new TargetInfo(p.Position, p.Map, false), MaintenanceType.None);
                    JojoDefOf.Jojo_TimeTeleport.PlayOneShot(info);

                    ThingSelectionUtility.SelectNextColonist();
                    this.CasterPawn.DeSpawn();

                    GenSpawn.Spawn(p, this.currentTarget.Cell, map);
                    p.drafter.Drafted = draftFlag;
                    CameraJumper.TryJumpAndSelect(p);
                }
                catch
                {
                    if (!this.CasterPawn.Spawned)
                    {
                        GenSpawn.Spawn(p, cell, map);
                        Log.Message("Exception occured when trying to blink - recovered pawn at position ability was used from.");
                    }
                }
            }
            else
            {
                return false;
            }


            /*IntVec3 newPos = this.CurrentTarget.Cell;
            this.CasterPawn.SetPositionDirect(newPos);*/

            return true;
        }
    }
}
