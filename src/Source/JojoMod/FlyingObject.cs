using RimWorld;
using System;
using UnityEngine;
using Verse;

namespace JojoMod
{ 
	public class FlyingObject : ThingWithComps
	{
		protected Vector3 destination;

		protected Thing flyingThing;

		public DamageInfo? impactDamage;

		protected Thing launcher;

		protected Vector3 origin;

		protected float speed = 30f;

		protected int ticksToImpact;

		protected Thing usedTarget;

		protected int StartingTicksToImpact
		{
			get
			{
				int num = Mathf.RoundToInt((this.origin - this.destination).magnitude / (this.speed / 100f));
				if (num < 1)
				{
					num = 1;
				}
				return num;
			}
		}

		protected IntVec3 DestinationCell
		{
			get
			{
				return new IntVec3(this.destination);
			}
		}

		public virtual Vector3 ExactPosition
		{
			get
			{
				Vector3 vector = (this.destination - this.origin) * (1f - (float)this.ticksToImpact / (float)this.StartingTicksToImpact);
				return this.origin + vector + Vector3.up * this.def.Altitude;
			}
		}

		public virtual Quaternion ExactRotation
		{
			get
			{
				return Quaternion.LookRotation(this.destination - this.origin);
			}
		}

		public override Vector3 DrawPos
		{
			get
			{
				return this.ExactPosition;
			}
		}

		public override void ExposeData()
		{
			base.ExposeData();
			Scribe_Values.Look<Vector3>(ref this.origin, "origin", default(Vector3), false);
			Scribe_Values.Look<Vector3>(ref this.destination, "destination", default(Vector3), false);
			Scribe_Values.Look<int>(ref this.ticksToImpact, "ticksToImpact", 0, false);
			Scribe_References.Look<Thing>(ref this.usedTarget, "usedTarget", false);
			Scribe_References.Look<Thing>(ref this.launcher, "launcher", false);
			Scribe_References.Look<Thing>(ref this.flyingThing, "flyingThing", false);
		}

		public void Launch(Thing launcher, LocalTargetInfo targ, Thing flyingThing, DamageInfo? impactDamage)
		{
			this.Launch(launcher, base.Position.ToVector3Shifted(), targ, flyingThing, impactDamage);
		}

		public void Launch(Thing launcher, LocalTargetInfo targ, Thing flyingThing)
		{
			this.Launch(launcher, base.Position.ToVector3Shifted(), targ, flyingThing, null);
		}

		public void Launch(Thing launcher, Vector3 origin, LocalTargetInfo targ, Thing flyingThing, DamageInfo? newDamageInfo = null)
		{
			if (flyingThing.Spawned)
			{
				flyingThing.DeSpawn(0);
			}
			this.launcher = launcher;
			this.origin = origin;
			this.impactDamage = newDamageInfo;
			this.flyingThing = flyingThing;
			if (targ.Thing != null)
			{
				this.usedTarget = targ.Thing;
			}
			this.destination = targ.Cell.ToVector3Shifted() + new Vector3(Rand.Range(-0.3f, 0.3f), 0f, Rand.Range(-0.3f, 0.3f));
			this.ticksToImpact = this.StartingTicksToImpact;
		}

		public override void Tick()
		{
			base.Tick();
			Vector3 arg_0C_0 = this.ExactPosition;
			this.ticksToImpact--;
			if (!GenGrid.InBounds(this.ExactPosition, base.Map))
			{
				this.ticksToImpact++;
				base.Position = (IntVec3Utility.ToIntVec3(this.ExactPosition));
				this.Destroy(0);
				return;
			}
			base.Position = (IntVec3Utility.ToIntVec3(this.ExactPosition));
			if (this.ticksToImpact > 0)
			{
				return;
			}
			if (GenGrid.InBounds(this.DestinationCell, base.Map))
			{
				base.Position = (this.DestinationCell);
			}
			this.ImpactSomething();
		}

		public override void Draw()
		{
			if (this.flyingThing == null)
			{
				return;
			}
			if (this.flyingThing is Pawn)
			{
				if (!IntVec3Utility.ToIntVec3(this.DrawPos).IsValid)
				{
					return;
				}
				Pawn expr_37 = this.flyingThing as Pawn;
				if (expr_37 != null)
				{
					expr_37.Drawer.DrawAt(this.DrawPos);
				}
			}
			else
			{
				Graphics.DrawMesh(MeshPool.plane10, this.DrawPos, this.ExactRotation, this.flyingThing.def.DrawMatSingle, 0);
			}
			base.Comps_PostDraw();
		}

		private void ImpactSomething()
		{
			if (this.usedTarget == null)
			{
				this.Impact(null);
				return;
			}
			Pawn pawn = this.usedTarget as Pawn;
			if (pawn != null && PawnUtility.GetPosture(pawn) != null && GenGeo.MagnitudeHorizontalSquared(this.origin - this.destination) >= 20.25f && Rand.Value > 0.2f)
			{
				this.Impact(null);
				return;
			}
			this.Impact(this.usedTarget);
		}

		protected virtual void Impact(Thing hitThing)
		{
			GenSpawn.Spawn(this.flyingThing, base.Position, base.Map, 0);
			if (this.impactDamage.HasValue)
			{
				for (int i = 0; i < 3; i++)
				{
					this.flyingThing.TakeDamage(this.impactDamage.Value);
				}
			}
			this.Destroy(0);
		}
	}
}
