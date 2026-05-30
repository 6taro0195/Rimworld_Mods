using RimWorld;
using Verse;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace JojoMod
{
	[StaticConstructorOnStartup]
	public class HediffComp_StandOn : HediffComp
	{
        private float energy;

        private Mote mote;

        private bool initializing = true;
        public string labelCap
        {
            get
            {
                return base.Def.LabelCap;
            }
        }

        public string label
        {
            get
            {
                return base.Def.label;
            }
        }

        private float EnergyLossPerTick
        {
            get
            {
                return 0.000166667f;
            }
        }

        private void Initialize()
        {
            Pawn pawn = base.Pawn;

            mote = (Mote)ThingMaker.MakeThing(JojoDefOf.StarPlatinumModel);
            mote.Scale = Rand.Range(2f, 2.4f);

            Vector3 vec = pawn.DrawPos;
            vec.x += 0.45f;
            vec.z += 0.6f;
            mote.exactPosition = vec;

            GenSpawn.Spawn(mote, pawn.Position, pawn.Map);

            this.energy = 2f;
        }

        public override void CompPostTick(ref float severityAdjustment)
        {
            base.CompPostTick(ref severityAdjustment);

            bool flag = base.Pawn != null;
            if (flag)
            {
                if (initializing)
                {
                    initializing = false;
                    this.Initialize();
                }
            }

            Pawn pawn = base.Pawn;
            mote.Position = pawn.Position;

            Vector3 vec = pawn.DrawPos;
            vec.x += 0.45f;
            vec.z += 0.6f;
            mote.exactPosition = vec;

            this.energy -= this.EnergyLossPerTick;
            bool flag5 = this.energy <= 0.2;
            if (flag5)
            {
                //CheckStopTime.curTimeSpeed = isTimeStop.Normal;
                severityAdjustment = -10f;
            }

            base.Pawn.SetPositionDirect(base.Pawn.Position);

        }
    }
}
