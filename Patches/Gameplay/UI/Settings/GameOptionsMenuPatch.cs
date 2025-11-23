using System;
using System.Runtime.CompilerServices;
using HarmonyLib;

namespace BetterAmongUs.Patches.Gameplay.UI.Settings
{
	// Token: 0x02000021 RID: 33
	[HarmonyPatch(typeof(GameOptionsMenu))]
	internal static class GameOptionsMenuPatch
	{
		// Token: 0x06000078 RID: 120 RVA: 0x000064E4 File Offset: 0x000046E4
		
		[HarmonyPatch("CreateSettings")]
		[HarmonyPrefix]
		private static bool CreateSettings_Prefix(GameOptionsMenu __instance)
		{
			return !(__instance == GameSettingMenuPatch.BetterSettingsTab.AUTab);
		}
	}
}
