using AbilityUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using Verse;
using Verse.AI;
using RimWorld.Planet;
using Verse.AI.Group;
using RimWorld;

//Give a time stop button
namespace JojoMod
{
    [CompilerGenerated]
    [Serializable]
    [StaticConstructorOnStartup]
    public class CompTimeStopUser : CompAbilityUser
    {

        private bool gaveAbilities = false;
        private bool gaveStand = false;
        private int autotick = 0;

        private bool IsStandHas
        {
            get
            {
                if (!Pawn.story.traits.HasTrait(JojoDefOf.StarPlatinumUser)) return false;
                return true;
            }
        }

        //Conditions for being given a time stop
        private bool IsStandOn
        {
            get
            {
                if (Pawn.health.hediffSet == null) return false;
                if (!Pawn.health.hediffSet.HasHediff(JojoDefOf.StandOnHD, false)) return false;
                //if (!PartyHuntHandler.WorldSettings.PawnIsPartyHunting(Pawn)) return false;

                return true;
            }
        }

        private bool IsAutoCast
        {
            get
            {
                if (!AutoStandAttackHandler.WorldSettings.PawnIsAutoCasting(Pawn)) return false;
                return true;
            }
        }

        public override bool TryTransformPawn() => IsStandHas;

        public override void CompTick()
        {
            base.CompTick();

            if (Pawn.Spawned != true && !this.Pawn.IsColonist) return;

            Pawn pawn = base.Pawn;

            if (IsStandHas)
            {
                CheckStandOnTick();
            }

            if (IsStandOn)
            {
                PostInitializeTick();

                if (IsAutoCast)
                {
                    autotick++;
                    if (autotick == 6)
                    {
                        TickAutoAttack();
                        autotick = 0;
                    }
                }
            }
            else
            {
                this.RemovePawnAbility(JojoDefOf.OrarushAbility);
                this.RemovePawnAbility(JojoDefOf.SingleOraPunchAbility);
                this.RemovePawnAbility(JojoDefOf.StandPushAbility);
                this.RemovePawnAbility(JojoDefOf.StandShieldAbility);
                this.RemovePawnAbility(JojoDefOf.TimeStopAbility);
                this.RemovePawnAbility(JojoDefOf.TeleportAbility);
                gaveAbilities = false;
            }
        }

        private void CheckStandOnTick()
        {
            if (Pawn.Spawned != true) return;
            if (Pawn.story == null) return;

            if (!gaveStand)
            {
                this.Initialize();
                this.AddPawnAbility(JojoDefOf.StarPlatinumOn);
                gaveStand = true;
            }
        }

        private void PostInitializeTick()
        {
            if (Pawn.Spawned != true) return;
            if (Pawn.story == null) return;

            if (!gaveAbilities)
            {
                this.AddPawnAbility(JojoDefOf.SingleOraPunchAbility);
                this.AddPawnAbility(JojoDefOf.OrarushAbility);
                this.AddPawnAbility(JojoDefOf.StandPushAbility);
                this.AddPawnAbility(JojoDefOf.StandShieldAbility);
                this.AddPawnAbility(JojoDefOf.TimeStopAbility);
                this.AddPawnAbility(JojoDefOf.TeleportAbility);
                gaveAbilities = true;
            }
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref this.gaveAbilities, "gaveAbilities", false);
            Scribe_Values.Look(ref this.gaveStand, "gaveStand", false);
        }

        private List<IntVec3> CellsToProtect;

        public void TickAutoAttack()
        {
            ReCalibrateCells();

            foreach (IntVec3 square in this.CellsToProtect)
            {
                AutoAttack(square);
            }
        }

        public void ReCalibrateCells()
        {

            this.CellsToProtect = new List<IntVec3>();

            Pawn pawn = base.Pawn;

            IEnumerable<IntVec3> _AllSquares = GenRadial.RadialCellsAround(pawn.Position, 3f, false);

            foreach (IntVec3 _Square in _AllSquares)
            {
                //if (Vectors.VectorSize(_Square) >= (float)this.m_Field_Radius - 1.5f)
                if (Vectors.EuclDist(_Square, pawn.Position) >= 2f - 1.5f)
                {
                    this.CellsToProtect.Add(_Square);
                }
            }
        }

        virtual public void AutoAttack(IntVec3 square)
        {
            Pawn pawn = base.Pawn;

            Map Maps = pawn.Map;

            if (!square.InBounds(Maps))
            {
                return;
            }

            List<Thing> things = Maps.thingGrid.ThingsListAt(square);

            for (int i = 0, l = things.Count(); i < l; i++)
            {
                if (things[i] != null && things[i] is Pawn)
                {
                    Pawn TargetValue = (Pawn)things[i];

                    if (!TargetValue.Destroyed && !TargetValue.IsColonist)
                    { 

                        bool attack = true;

                        if (TargetValue.AnimalOrWildMan() && !TargetValue.IsWildMan())
                        {
                            if (!(TargetValue.MentalState is MentalState_Manhunter))
                            {
                                attack = false;
                            }
                        }
                        else
                        {
                            if (!(TargetValue.mindState.enemyTarget == pawn))
                            {
                                attack = false;
                            }
                        }

                        ShootLine shootLine;
                        if (!TryFindShootLineFromTo(pawn.Position, TargetValue, out shootLine))
                        {
                            attack = false;
                        }

                        if (TargetValue.Downed)
                        {
                            attack = false;
                        }

                        if (attack)
                        {
                            //Detect proper collision using angles

                            Projectile projectile = (Projectile)GenSpawn.Spawn(ThingDef.Named("Projectile_OraBarrage"), pawn.Position, pawn.Map, 0);

                            var all = ProjectileHitFlags.All;

                            ThingWithComps thingWithComps = null;
                            if (pawn.equipment.Primary != null)
                            {
                                thingWithComps = pawn.equipment.Primary;
                            }

                            projectile.Launch(pawn, pawn.Position.ToVector3(), new LocalTargetInfo(TargetValue.Position), TargetValue, all, false, thingWithComps);
                        }
                    }
                }
            }
        }

        public bool TryFindShootLineFromTo(IntVec3 root, LocalTargetInfo targ, out ShootLine resultingLine)
        {
            if (targ.HasThing && targ.Thing.Map != this.Pawn.Map)
            {
                resultingLine = default(ShootLine);
                return false;
            }
            resultingLine = new ShootLine(root, targ.Cell);
            if (!GenSight.LineOfSightToEdges(root, targ.Cell, this.Pawn.Map, true, null))
            {
                return false;
            }
            return true;
        }
    }
}
