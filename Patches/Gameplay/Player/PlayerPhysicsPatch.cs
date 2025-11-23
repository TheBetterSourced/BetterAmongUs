using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using HarmonyLib;

namespace BetterAmongUs.Patches.Gameplay.Player
{
	// Token: 0x02000031 RID: 49
	
	
	[HarmonyPatch(typeof(PlayerPhysics))]
	internal static class PlayerPhysicsPatch
	{
		// Token: 0x060000A5 RID: 165 RVA: 0x000084C4 File Offset: 0x000066C4
		[HarmonyPatch("BootFromVent")]
		[HarmonyPostfix]
		private static void BootFromVent_Postfix(PlayerPhysics __instance, int ventId)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 3);
			defaultInterpolatedStringHandler.AppendFormatted(__instance.myPlayer.Data.PlayerName);
			defaultInterpolatedStringHandler.AppendLiteral(" Has been booted from vent: ");
			defaultInterpolatedStringHandler.AppendFormatted<int>(ventId);
			defaultInterpolatedStringHandler.AppendLiteral(", as ");
			defaultInterpolatedStringHandler.AppendFormatted(__instance.myPlayer.Data.RoleType.GetRoleName());
			Logger.LogPrivate(defaultInterpolatedStringHandler.ToStringAndClear(), "EventLog", false);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00008548 File Offset: 0x00006748
		[HarmonyPatch("CoEnterVent")]
		[HarmonyPostfix]
		private static void CoEnterVent_Postfix(PlayerPhysics __instance, int id)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 3);
			defaultInterpolatedStringHandler.AppendFormatted(__instance.myPlayer.Data.PlayerName);
			defaultInterpolatedStringHandler.AppendLiteral(" Has entered vent: ");
			defaultInterpolatedStringHandler.AppendFormatted<int>(id);
			defaultInterpolatedStringHandler.AppendLiteral(", as ");
			defaultInterpolatedStringHandler.AppendFormatted(__instance.myPlayer.Data.RoleType.GetRoleName());
			Logger.LogPrivate(defaultInterpolatedStringHandler.ToStringAndClear(), "EventLog", false);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000085CC File Offset: 0x000067CC
		[HarmonyPatch("CoExitVent")]
		[HarmonyPostfix]
		private static void CoExitVent_Postfix(PlayerPhysics __instance, int id)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
			defaultInterpolatedStringHandler.AppendFormatted(__instance.myPlayer.Data.PlayerName);
			defaultInterpolatedStringHandler.AppendLiteral(" Has exit vent: ");
			defaultInterpolatedStringHandler.AppendFormatted<int>(id);
			defaultInterpolatedStringHandler.AppendLiteral(", as ");
			defaultInterpolatedStringHandler.AppendFormatted(__instance.myPlayer.Data.RoleType.GetRoleName());
			Logger.LogPrivate(defaultInterpolatedStringHandler.ToStringAndClear(), "EventLog", false);
		}
	}
}
