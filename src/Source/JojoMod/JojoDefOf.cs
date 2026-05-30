using RimWorld;
using Verse;
using UnityEngine;
using HugsLib.Utils;

//Set def
namespace JojoMod
{
	[DefOf]
	public static class JojoDefOf
	{
		public static AbilityUser.AbilityDef TimeStopAbility;
		public static AbilityUser.AbilityDef SingleOraPunchAbility;
		public static AbilityUser.AbilityDef OrarushAbility;
		public static AbilityUser.AbilityDef StarPlatinumOn;
		public static AbilityUser.AbilityDef StandShieldAbility;
		public static AbilityUser.AbilityDef StandPushAbility;
		public static AbilityUser.AbilityDef TeleportAbility;

		public static HediffDef TimeStopAbilityHD;
		public static HediffDef TimeStopShieldHD;
		public static HediffDef StandOnHD;
		public static HediffDef StandShieldHD;

		public static ThingDef TimeStopEffect;
		public static ThingDef TimeStopEffectSecond;
		public static ThingDef TimeStopEffectSmall;
		public static ThingDef TimeStopEffectSmallSecond;
		public static ThingDef TimeStopEffectSmallThird;
		public static ThingDef TimeStopEffectSmallForce;

		public static ThingDef TimeTeleportEffect;

		public static ThingDef StarPlatinumModel;

		public static TraitDef StarPlatinumUser;

		public static JobDef JojoCastAbilityVerb;
		public static JobDef JojoCastAbilitySelf;

		public static SoundDef Jojo_TimeStopStart;
		public static SoundDef Jojo_TimeStopEnd;
		public static SoundDef Jojo_TimeTeleport;

		[StaticConstructorOnStartup]
		public static class Textures
		{
			public static Texture2D autostandattack;

			static Textures()
			{
				foreach (var fieldInfo in typeof(Textures).GetFields(HugsLibUtility.AllBindingFlags))
				{
					fieldInfo.SetValue(null, ContentFinder<Texture2D>.Get(fieldInfo.Name));
				}
			}
		}
	}
}
