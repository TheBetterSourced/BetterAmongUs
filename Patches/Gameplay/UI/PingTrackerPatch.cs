using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Mono;
using HarmonyLib;

namespace BetterAmongUs.Patches.Gameplay.UI
{
	// Token: 0x02000019 RID: 25
	[HarmonyPatch(typeof(PingTracker))]
	internal static class PingTrackerPatch
	{
		// Token: 0x0600006B RID: 107 RVA: 0x00005BEC File Offset: 0x00003DEC
		
		[HarmonyPatch("Update")]
		[HarmonyPrefix]
		private static bool Prefix(PingTracker __instance)
		{
			__instance.gameObject.AddComponent<BetterPingTracker>().SetUp(__instance.text, __instance.aspectPosition);
			__instance.enabled = false;
			return false;
		}
	}
}
