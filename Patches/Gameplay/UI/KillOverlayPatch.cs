using System;
using BetterAmongUs.Helpers;
using HarmonyLib;

namespace BetterAmongUs.Patches.Gameplay.UI
{
	// Token: 0x02000016 RID: 22
	[HarmonyPatch(typeof(KillOverlay))]
	internal static class KillOverlayPatch
	{
		// Token: 0x06000066 RID: 102 RVA: 0x00005AE0 File Offset: 0x00003CE0
		[HarmonyPatch("ShowKillAnimation", new Type[]
		{
			typeof(OverlayKillAnimation),
			typeof(NetworkedPlayerInfo),
			typeof(NetworkedPlayerInfo)
		})]
		[HarmonyPrefix]
		private static bool ShowKillAnimation_Prefix()
		{
			return PlayerControl.LocalPlayer.IsAlive();
		}
	}
}
