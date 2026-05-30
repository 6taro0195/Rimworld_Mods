using RimWorld.Planet;
using Verse;

namespace JojoMod
{
	/// <summary>
	/// Store settings for a specific world save file
	/// </summary>
	public class WorldSettings : WorldComponent {


		private AutoStandAttackSettings autoAttack;
		public AutoStandAttackSettings AutoAttack {
			get { return autoAttack ?? (autoAttack = new AutoStandAttackSettings()); }
			set { autoAttack = value; }
		}

		public override void ExposeData() {
			Scribe_Deep.Look(ref autoAttack, "partyHunt");
		}

		public WorldSettings(World world) : base(world) {
		}
	}
}