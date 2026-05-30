using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace JojoMod
{
	/// <summary>
	/// A toggle button with context options to switch party hunting mode for a pawn.
	/// </summary>
	public class Command_AutoStandAttack : Command_Toggle {

		private static AutoStandAttackSettings WorldSettings {
			get { return JojoModController.Instance.WorldSettings.AutoAttack; }
		}

		private readonly Pawn pawn;

		public Command_AutoStandAttack(Pawn pawn) {
			this.pawn = pawn;
			icon = JojoDefOf.Textures.autostandattack;
			defaultLabel = "AutoStandAttack_label".Translate();
			defaultDesc = "AutoStandAttack_desc".Translate();
			isActive = () => WorldSettings.PawnIsAutoCasting(pawn);
			toggleAction = ToggleAction;
			hotKey = KeyBindingDefOf.Misc9;
			disabledReason = TryGetDisabledReason(pawn);
			disabled = disabledReason != null;
		}

		private void ToggleAction() {
			WorldSettings.TogglePawnAutoCasting(pawn, !WorldSettings.PawnIsAutoCasting(pawn));
		}

		public override GizmoResult GizmoOnGUI(Vector2 topLeft, float maxWidth, GizmoRenderParms renderParams) {
			var result = base.GizmoOnGUI(topLeft, maxWidth, renderParams);
			return result;
		}

		public override bool InheritFloatMenuInteractionsFrom(Gizmo other) {
			// activate context menu items only for one selected pawn
			return false;
		}

		private string TryGetDisabledReason(Pawn forPawn) {
			return forPawn.WorkTagIsDisabled(WorkTags.Violent)
				? "IsIncapableOfViolenceShort".Translate().CapitalizeFirst()
				: null;
		}
	}
}