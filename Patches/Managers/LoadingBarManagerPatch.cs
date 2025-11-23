using System;
using HarmonyLib;

namespace BetterAmongUs.Patches.Managers
{
	// Token: 0x0200000F RID: 15
	[HarmonyPatch(typeof(LoadingBarManager))]
	internal static class LoadingBarManagerPatch
	{
		// Token: 0x06000058 RID: 88 RVA: 0x000048F8 File Offset: 0x00002AF8
		[HarmonyPatch("SetLoadingPercent")]
		[HarmonyPrefix]
		private static bool SetLoadingPercent_Prefix()
		{
			return false;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000490C File Offset: 0x00002B0C
		[HarmonyPatch("ToggleLoadingBar")]
		[HarmonyPrefix]
		private static bool ToggleLoadingBart_Prefix()
		{
			return false;
		}
	}
}
