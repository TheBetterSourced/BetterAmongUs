using System;
using System.Runtime.CompilerServices;
using AmongUs.Data.Player;
using HarmonyLib;

namespace BetterAmongUs.Patches.Client
{
	// Token: 0x02000035 RID: 53
	// Disabled: IsBanned method doesn't exist in current game version
	// [HarmonyPatch(typeof(PlayerBanData))]
	internal static class DisconnectPenaltyPatch
	{
		// Token: 0x060000B5 RID: 181 RVA: 0x00008006 File Offset: 0x00006206
		// [HarmonyPatch("IsBanned")]
		// [HarmonyPrefix]
		// private static bool IsBanned_Prefix(PlayerBanData __instance, ref bool __result)
		// {
		// 	__instance.BanPoints = 0f;
		// 	__instance.banPoints = 0f;
		// 	__result = false;
		// 	return false;
		// }
	}
}
