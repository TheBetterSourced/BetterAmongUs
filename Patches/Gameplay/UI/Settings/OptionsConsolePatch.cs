using System;
using System.Runtime.CompilerServices;
using HarmonyLib;

namespace BetterAmongUs.Patches.Gameplay.UI.Settings
{
	// Token: 0x02000024 RID: 36
	[HarmonyPatch(typeof(OptionsConsole))]
	internal static class OptionsConsolePatch
	{
		// Token: 0x0600007E RID: 126 RVA: 0x00006EBE File Offset: 0x000050BE
		
		[HarmonyPatch("CanUse")]
		[HarmonyPrefix]
		private static void CanUse_Prefix(OptionsConsole __instance)
		{
			__instance.HostOnly = false;
		}
	}
}
