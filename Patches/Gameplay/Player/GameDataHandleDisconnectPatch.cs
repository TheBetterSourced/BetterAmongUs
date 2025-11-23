using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Mono;
using HarmonyLib;

namespace BetterAmongUs.Patches.Gameplay.Player
{
	// Token: 0x0200002B RID: 43
	[HarmonyPatch(typeof(GameData))]
	[HarmonyPatch("HandleDisconnect")]
	[HarmonyPatch(0)]
	[HarmonyPatch(new Type[]
	{
		typeof(PlayerControl),
		typeof(DisconnectReasons)
	})]
	internal static class GameDataHandleDisconnectPatch
	{
		// Token: 0x06000097 RID: 151 RVA: 0x00007ECC File Offset: 0x000060CC
		
		private static void Prefix([HarmonyArgument(0)] PlayerControl player, [HarmonyArgument(1)] DisconnectReasons reason)
		{
			bool flag = player.BetterData() != null;
			if (flag)
			{
				player.BetterData().DisconnectReason = reason;
			}
			GameDataShowNotificationPatch.BetterShowNotification(player.Data, reason, "");
		}
	}
}
