using System.Collections.Generic;
using Verse;

namespace JojoMod
{
	public class AutoStandAttackSettings : IExposable {
		private HashSet<int> AutoCastingPawns = new HashSet<int>();

		public void ExposeData() {
			// convert to list for serialization
			var autoCastingList = new List<int>(AutoCastingPawns);
			Scribe_Collections.Look(ref autoCastingList, "pawns");
			AutoCastingPawns = new HashSet<int>(autoCastingList);
		}

		public bool PawnIsAutoCasting(Pawn pawn) {
			return AutoCastingPawns.Contains(pawn.thingIDNumber);
		}

		public void TogglePawnAutoCasting(Pawn pawn, bool enable) {
			var id = pawn.thingIDNumber;
			if (enable) {
				AutoCastingPawns.Add(id);
			} else {
				AutoCastingPawns.Remove(id);
			}
		}
	}
}