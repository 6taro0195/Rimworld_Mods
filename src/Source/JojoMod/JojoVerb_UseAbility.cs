using System;
using System.Collections.Generic;
using System.Diagnostics;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.Sound;
using AbilityUser;

namespace JojoMod
{
    public class JojoVerb_UseAbility : Verb_UseAbility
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

        protected override bool TryCastShot()
        {
            var result = false;

            TargetsAoE.Clear();
            UpdateTargets();
            var props = UseAbilityProps;

            for (var i = 0; i < TargetsAoE.Count; i++)
            {
                var target = TargetsAoE[i];

                var flag = TryFindShootLineFromTo(caster.Position, target, out var shootLine);

                if (verbProps.requireLineOfSight && verbProps.stopBurstWithoutLos && !flag)
                {
                    result = false;
                }
                else
                {
                    result = true;
                }
            }

            if (result == false)
            {
                Ability.Notify_AbilityFailed(props.refundsPointsAfterFailing);
            }
            else
            {
                base.TryCastShot();
            }

            return result;
        }
    }
}
