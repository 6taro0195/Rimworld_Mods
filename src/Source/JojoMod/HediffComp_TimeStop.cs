using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using Verse;
using Verse.Sound;

//Effect when the time stop buff is on
namespace JojoMod
{

    [StaticConstructorOnStartup]
    public class HediffComp_TimeStop : HediffComp
    {

        private float energy;
        private int stoptick;

        private Mote mote;
        private Mote mote2;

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
            Vector3 vec = pawn.DrawPos;



            mote = (Mote)ThingMaker.MakeThing(JojoDefOf.TimeStopEffect);
            mote.Scale = Rand.Range(2f, 2.4f);
            mote.exactPosition = vec;
            GenSpawn.Spawn(mote, pawn.Position, pawn.Map);

            mote2 = (Mote)ThingMaker.MakeThing(JojoDefOf.TimeStopEffectSecond);
            mote2.Scale = Rand.Range(2f, 2.4f);
            mote2.exactPosition = vec;
            GenSpawn.Spawn(mote2, pawn.Position, pawn.Map);

            this.energy = 0.3f;
            this.stoptick = 1;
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
            Vector3 vec = pawn.DrawPos;

            this.stoptick++;

            if (stoptick == 5)
            {
                Mote mote3 = (Mote)ThingMaker.MakeThing(JojoDefOf.TimeStopEffectSmall);
                mote3.Scale = Rand.Range(1f, 1.2f);
                mote3.exactPosition = vec;
                GenSpawn.Spawn(mote3, pawn.Position, pawn.Map);
            }

            if (stoptick == 15)
            {
                Mote mote3 = (Mote)ThingMaker.MakeThing(JojoDefOf.TimeStopEffectSmallSecond);
                mote3.Scale = Rand.Range(1f, 1.2f);
                mote3.exactPosition = vec;
                GenSpawn.Spawn(mote3, pawn.Position, pawn.Map);
            }

            if (stoptick == 20)
            {
                Mote mote3 = (Mote)ThingMaker.MakeThing(JojoDefOf.TimeStopEffectSmallThird);
                mote3.Scale = Rand.Range(1.5f, 1.7f);
                mote3.exactPosition = vec;
                GenSpawn.Spawn(mote3, pawn.Position, pawn.Map);
            }

            if (stoptick == 25)
            {
                Mote mote3 = (Mote)ThingMaker.MakeThing(JojoDefOf.TimeStopEffectSmallForce);
                mote3.Scale = Rand.Range(1.5f, 1.7f);
                mote3.exactPosition = vec;
                GenSpawn.Spawn(mote3, pawn.Position, pawn.Map);
            }


            this.energy -= this.EnergyLossPerTick;
            bool flag5 = this.energy <= 0.2;
            if (flag5)
            {
                SoundInfo info = SoundInfo.InMap(new TargetInfo(pawn.Position, pawn.Map, false), MaintenanceType.None);
                JojoDefOf.Jojo_TimeStopEnd.PlayOneShot(info);

                //CheckStopTime.curTimeSpeed = isTimeStop.Normal;
                severityAdjustment = -10f;
            }

            base.Pawn.SetPositionDirect(base.Pawn.Position);
        }

        public override void CompExposeData()
        {
            base.CompExposeData();
            Scribe_Values.Look<float>(ref this.energy, "energy", 0f, false);
        }

        public void TickProtection()
        {

            if(CellsToProtect == null)
            {
                ReCalibrateCells();
            }

            foreach (IntVec3 square in this.CellsToProtect)
            {
                ProtectSquare(square);
            }

        }

        //List<IntVec3> m_CellsToProtect = null;

        private List<IntVec3> CellsToProtect;

        public void ReCalibrateCells()
        {

            this.CellsToProtect = new List<IntVec3>();

            Pawn pawn = base.Pawn;

            IEnumerable<IntVec3> _AllSquares = GenRadial.RadialCellsAround(pawn.Position, 2f, false);

            foreach (IntVec3 _Square in _AllSquares)
            {
                //if (Vectors.VectorSize(_Square) >= (float)this.m_Field_Radius - 1.5f)
                if (Vectors.EuclDist(_Square, pawn.Position) >= 2f - 1.5f)
                {
                    this.CellsToProtect.Add(_Square);
 
                }
            }
        }

        virtual public void ProtectSquare(IntVec3 square)
        {
            Pawn pawn = base.Pawn;

            Map Maps = pawn.Map;

            /*if (!square.InBounds(Maps))
            {
                return;
            }*/

            List<Thing> things = Maps.thingGrid.ThingsListAt(square);
            List<Thing> thingsToDestroy = new List<Thing>();

            for (int i = 0, l = things.Count(); i < l; i++)
            {
                if (things[i] != null && things[i] is Projectile)
                {
                    Projectile pr = (Projectile)things[i];
                    if (!pr.Destroyed && !pr.def.projectile.flyOverhead)
                    {
                        bool wantToIntercept = true; //弾丸を止める

                        if (wantToIntercept)
                        {

                            //Detect proper collision using angles
                            Quaternion targetAngle = pr.ExactRotation;

                            Vector3 projectilePosition2D = pr.ExactPosition;
                            projectilePosition2D.y = 0;

                            Vector3 shieldPosition2D = Vectors.IntVecToVec(pawn.Position);
                            shieldPosition2D.y = 0;

                            Quaternion shieldProjAng = Quaternion.LookRotation(projectilePosition2D - shieldPosition2D);

                            if ((Quaternion.Angle(targetAngle, shieldProjAng) > 90))
                            {
                                //On hit effects
                                //MoteMaker.ThrowLightningGlow(pr.ExactPosition, Maps, 0.5f);

                                //On hit sound
                                //HitSoundDef.PlayOneShot((SoundInfo)new TargetInfo(this.Position, this.Map, false));

                                //add projectile to the list of things to be destroyed
                                thingsToDestroy.Add(pr);
                            }

                        }
                    }
                }
            }

            foreach (Thing currentThing in thingsToDestroy)
            {
                currentThing.Destroy();
            }

        }

        Material currentMatrialColour;

        private float m_ColourRed = 0.5F;
        private float m_ColourGreen = 0.5F;
        private float m_ColourBlue = 0.5F;

        public int m_FieldRadius_Avalable = 30;
        public int m_FieldRadius_Requested = 999;

        public void DrawField(Vector3 center)
        {
            DrawSubField(center, 20);
        }

        public void DrawSubField(Vector3 position, float shieldShieldRadius)
        {
            position = position + (new Vector3(0.5f, 0f, 0.5f));

            Vector3 s = new Vector3(shieldShieldRadius, 1f, shieldShieldRadius);
            Matrix4x4 matrix = default(Matrix4x4);
            matrix.SetTRS(position, Quaternion.identity, s);

            if (currentMatrialColour == null)
            {
                //Log.Message("Creating currentMatrialColour");
                currentMatrialColour = SolidColorMaterials.NewSolidColorMaterial(new Color(m_ColourRed, m_ColourGreen, m_ColourBlue, 0.15f), ShaderDatabase.MetaOverlay);
                //currentMatrialColour = SolidColorMaterials.NewSolidColorMaterial(new Color(0.5f, 0.0f, 0.0f, 0.15f), ShaderDatabase.MetaOverlay);
            }

            UnityEngine.Graphics.DrawMesh(JojoMod.Vectors.CircleMesh, matrix, currentMatrialColour, 0);

        }

    }
}
