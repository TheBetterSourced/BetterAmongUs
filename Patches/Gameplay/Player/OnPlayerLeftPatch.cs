using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using InnerNet;

namespace BetterAmongUs.Patches.Gameplay.Player
{
	// Token: 0x0200002F RID: 47
	[HarmonyPatch(typeof(AmongUsClient), "OnPlayerLeft")]
	internal static class OnPlayerLeftPatch
	{
		// Token: 0x0600009C RID: 156 RVA: 0x00008208 File Offset: 0x00006408
		
		private static void Postfix([HarmonyArgument(0)] ClientData data, [HarmonyArgument(1)] DisconnectReasons reason)
		{
		}
	}
}
