using HarmonyLib;
using RimWorld;
using System;
using System.Reflection;
using Verse;
using Verse.Sound;
using UnityEngine;
using System.Collections.Generic;
using System.Diagnostics;
using Verse.AI;
using RimWorld.Planet;
using AbilityUser;

namespace JojoMod
{
    [StaticConstructorOnStartup]
    static class HarmonyPatches
    {

        static HarmonyPatches() //our constructor
        {

            var harmonyInstance = new Harmony("rimworld.timestopmod");

            harmonyInstance.Patch(AccessTools.Method(typeof(TickManager), "TickManagerUpdate"),
                 new HarmonyMethod(typeof(HarmonyPatches), nameof(TickManagerUpdate_PreFix)), null);

            harmonyInstance.Patch(AccessTools.Method(typeof(Pawn), "Tick"),
                 new HarmonyMethod(typeof(HarmonyPatches), nameof(Tick_PreFix)), null);

            harmonyInstance.Patch(AccessTools.Method(typeof(Projectile), "Tick"),
                 new HarmonyMethod(typeof(HarmonyPatches), nameof(Projectile_PreFix)), null);

            harmonyInstance.Patch(AccessTools.Method(typeof(Projectile_Explosive), "Tick"),
                new HarmonyMethod(typeof(HarmonyPatches), nameof(Projectile_Explosive_PreFix)), null);

            harmonyInstance.Patch(AccessTools.Method(typeof(Sustainer), "End"),
                new HarmonyMethod(typeof(HarmonyPatches), nameof(End_PreFix)), null);

            harmonyInstance.Patch(AccessTools.Method(typeof(Map), "MapPreTick"),
                new HarmonyMethod(typeof(HarmonyPatches), nameof(MapPreTick_PreFix)), null);

            harmonyInstance.Patch(AccessTools.Method(typeof(AbilityUser.AbilityDef), "GetJob"),
                new HarmonyMethod(typeof(HarmonyPatches), nameof(GetJob_PreFix)), null);

            harmonyInstance.Patch(AccessTools.Method(typeof(Building_TurretGun), "Tick"),
             new HarmonyMethod(typeof(HarmonyPatches), nameof(Turret_PreFix)), null);


            /*harmonyInstance.Patch(AccessTools.Method(typeof(GenGrid), "InBounds", new Type[]
                {
                    typeof(IntVec3),
                    typeof(Map)
                }, null), new HarmonyMethod(typeof(HarmonyPatches), "IntVec3Inbounds_NullCheck_Prefix", null), null);*/


        }

        public static bool TickManagerUpdate_PreFix(TickManager __instance)
        {
            bool result;
            bool stopper = false;

            List<Map> allMaps = Find.Maps;

            //Check if the world pawn has a time stop buff

            /*if (CheckStopTime.curTimeSpeed == isTimeStop.Paused)
            {
                if (allMaps != null && allMaps.Count > 0)
                {
                    for (int i = 0; i < allMaps.Count; i++)
                    {
                        List<Pawn> mapPawns = allMaps[i].mapPawns.AllPawnsSpawned;

                        for (int j = 0; j < mapPawns.Count; j++)
                        {
                            mapPawns[j].Tick();
                        }
                    }
                }
            }*/

            if (allMaps != null && allMaps.Count > 0)
            {
                for (int i = 0; i < allMaps.Count; i++)
                {
                    List<Pawn> mapPawns = allMaps[i].mapPawns.AllPawnsSpawned;
                    for (int j = 0; j < mapPawns.Count; j++)
                    {
                        bool flag4 = mapPawns[j].health != null && mapPawns[j].health.hediffSet != null && mapPawns[j].health.hediffSet.HasHediff(JojoDefOf.TimeStopAbilityHD, false);
                        if (flag4)
                        {
                            stopper = true;
                            break;
                        }
                    }

                    if (stopper)
                    {
                        break;
                    }
                }
            }

            if (stopper)
            {
                CheckStopTime.curTimeSpeed = isTimeStop.Paused;
            }
            else
            {
                CheckStopTime.curTimeSpeed = isTimeStop.Normal;
            }

            result = true;
            return result;
        }

        public static bool Tick_PreFix(Pawn __instance)
        {
            Traverse traverse = Traverse.Create(__instance);

            /*  Pawn_PathFollower thing = traverse.Field("pather").GetValue<Pawn_PathFollower>();
                bool flag = thing != null;  */

            bool result = true;

            if (CheckStopTime.curTimeSpeed == isTimeStop.Paused)
            {
                if (__instance != null)
                {
                    if (__instance.health != null && __instance.health.hediffSet != null && !(__instance.health.hediffSet.HasHediff(JojoDefOf.TimeStopAbilityHD, false)))
                    {
                        result = false;
                    }
                }

                //result = false;
                return result;
            }

            return result;
        }

        public static bool Projectile_PreFix(Projectile __instance)
        {
            Traverse traverse = Traverse.Create(__instance);

            bool result = true;

            if (__instance.def == ThingDef.Named("Projectile_OraPunch") || __instance.def == ThingDef.Named("Projectile_OraBarrage"))
            {
                return result;
            }
            //int value = traverse.Field("ticksToImpact").GetValue<int>();

            //bool flag = thing != null;

            if (CheckStopTime.curTimeSpeed == isTimeStop.Paused)
            {
                result = false;
                return result;
            }

            return result;
        }

        public static bool Projectile_Explosive_PreFix(Projectile_Explosive __instance)
        {
            Traverse traverse = Traverse.Create(__instance);

            //int value = traverse.Field("ticksToImpact").GetValue<int>();

            //bool flag = thing != null;

            bool result = true;

            if (CheckStopTime.curTimeSpeed == isTimeStop.Paused)
            {
                result = false;
                return result;
            }

            return result;
        }

        public static bool Turret_PreFix(Building_TurretGun __instance)
        {
            Traverse traverse = Traverse.Create(__instance);

            //int value = traverse.Field("ticksToImpact").GetValue<int>();

            //bool flag = thing != null;

            bool result = true;

            if (CheckStopTime.curTimeSpeed == isTimeStop.Paused)
            {
                result = false;
                return result;
            }

            return result;
        }

        public static bool End_PreFix(Sustainer __instance)
        {
            Traverse traverse = Traverse.Create(__instance);

            //int value = traverse.Field("ticksToImpact").GetValue<int>();

            //bool flag = thing != null;

            bool result = true;

            if (CheckStopTime.curTimeSpeed == isTimeStop.Paused)
            {
                result = false;
                return result;
            }

            return result;
        }

        public static bool MapPreTick_PreFix(Projectile_Explosive __instance)
        {
            Traverse traverse = Traverse.Create(__instance);

            //int value = traverse.Field("ticksToImpact").GetValue<int>();

            //bool flag = thing != null;

            bool result = true;

            if (CheckStopTime.curTimeSpeed == isTimeStop.Paused)
            {
                result = false;
                return result;
            }

            return result;
        }

        public static bool GetJob_PreFix(AbilityUser.AbilityDef __instance, AbilityTargetCategory cat, LocalTargetInfo target, ref Job __result)
        {
            bool flag = __instance.abilityClass.FullName == "AbilityUser.PawnAbility";

            if (flag)
            {
                Job result;

                /*switch (cat)
                {
                    case AbilityTargetCategory.TargetSelf:
                        result = new Job(JojoDefOf.JojoCastAbilitySelf, target);
                        __result = result;
                        return false;
                    case AbilityTargetCategory.TargetThing:
                        result = new Job(JojoDefOf.JojoCastAbilityVerb, target);
                        __result = result;
                        return false;
                    case AbilityTargetCategory.TargetAoE:
                        result = new Job(JojoDefOf.JojoCastAbilityVerb, target);
                        __result = result;
                        return false;
                }*/

                result = new Job(JojoDefOf.JojoCastAbilityVerb, target);
                __result = result;
                return false;
            }
            return true;
        }
        
    }

    /*[HarmonyPatch(typeof(TickManager), "DoSingleTick", null)]
    public static class Test
    {
        private static bool Prefix(TickManager __instance)
        {
            bool result = true;

            if (CheckStopTime.curTimeSpeed == isTimeStop.Paused)
            {
                result = false;
                return result;
            }

            return result;
        }
    }*/
}
