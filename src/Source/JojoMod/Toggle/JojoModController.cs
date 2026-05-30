using System;
using HugsLib;
using HugsLib.Utils;
using UnityEngine;
using Verse;

namespace JojoMod {
	/// <summary>
	/// The hub of the mod. 
	/// </summary>
	[EarlyInit]
	public class JojoModController : ModBase {
		public static JojoModController Instance { get; private set; }

		public override string ModIdentifier {
			get { return "JotaroMod"; }
		}

		public WorldSettings WorldSettings { get; private set; }

		private JojoModController() {
			Instance = this;
		}
		public override void WorldLoaded() {
			WorldSettings = Find.World.GetComponent<WorldSettings>();
		}
	}
}