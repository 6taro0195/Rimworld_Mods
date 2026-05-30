using System;
using System.Collections.Generic;
using System.Linq;
using HugsLib.Utils;
using RimWorld;
using Verse;
using Verse.AI;

namespace JojoMod
{
	/// <summary>
	/// Draws controls, handles input, and provides job driving functionality for the "drafted hunting" tool.
	/// </summary>
	public static class AutoStandAttackHandler {

		public static AutoStandAttackSettings WorldSettings {
			get { return JojoModController.Instance.WorldSettings.AutoAttack; }
		}

		public static Gizmo TryGetGizmo(Pawn pawn) {
			if ( pawn.Name == null || !pawn.health.hediffSet.HasHediff(JojoDefOf.StandOnHD, false)) return null;
			return new Command_AutoStandAttack(pawn);
		}

		public static void OnPawnUndrafted(Pawn pawn) {
			WorldSettings.TogglePawnAutoCasting(pawn, false);
		}
	}
}