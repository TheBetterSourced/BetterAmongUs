using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Enums;
using BetterAmongUs.Items.OptionItems;
using BetterAmongUs.Managers;
using BetterAmongUs.Mono;
using HarmonyLib;

namespace BetterAmongUs.Patches.Gameplay.Player
{
	// Token: 0x02000030 RID: 48
	
	
	[HarmonyPatch(typeof(PlayerControl))]
	internal static class PlayerControlPatch
	{
		// Token: 0x0600009D RID: 157 RVA: 0x0000820B File Offset: 0x0000640B
		[HarmonyPatch("Start")]
		[HarmonyPostfix]
		private static void Start_Postfix(PlayerControl __instance)
		{
			BAUPlugin.AllPlayerControls.Add(__instance);
			OptionPlayerItem.UpdateAllValues();
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00008220 File Offset: 0x00006420
		[HarmonyPatch("OnDestroy")]
		[HarmonyPostfix]
		private static void OnDestroy_Postfix(PlayerControl __instance)
		{
			BAUPlugin.AllPlayerControls.Remove(__instance);
			OptionPlayerItem.UpdateAllValues();
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00008238 File Offset: 0x00006438
		[HarmonyPatch("MurderPlayer")]
		[HarmonyPostfix]
		private static void MurderPlayer_Postfix(PlayerControl __instance, PlayerControl target)
		{
			bool flag = target == null;
			if (!flag)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 3);
				defaultInterpolatedStringHandler.AppendFormatted(__instance.Data.PlayerName);
				defaultInterpolatedStringHandler.AppendLiteral(" Has killed ");
				defaultInterpolatedStringHandler.AppendFormatted(target.Data.PlayerName);
				defaultInterpolatedStringHandler.AppendLiteral(" as ");
				defaultInterpolatedStringHandler.AppendFormatted(__instance.Data.RoleType.GetRoleName());
				Logger.LogPrivate(defaultInterpolatedStringHandler.ToStringAndClear(), "EventLog", false);
				ExtendedRoleInfo roleInfo = __instance.BetterData().RoleInfo;
				int kills = roleInfo.Kills;
				roleInfo.Kills = kills + 1;
				HostManager.SyncNames(NameSyncType.Gameplay);
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000082F0 File Offset: 0x000064F0
		[HarmonyPatch("Shapeshift")]
		[HarmonyPostfix]
		private static void Shapeshift_Postfix(PlayerControl __instance, PlayerControl targetPlayer, bool animate)
		{
			bool flag = targetPlayer == null;
			if (!flag)
			{
				bool flag2 = __instance != targetPlayer;
				if (flag2)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 3);
					defaultInterpolatedStringHandler.AppendFormatted(__instance.Data.PlayerName);
					defaultInterpolatedStringHandler.AppendLiteral(" Has Shapeshifted into ");
					defaultInterpolatedStringHandler.AppendFormatted(targetPlayer.Data.PlayerName);
					defaultInterpolatedStringHandler.AppendLiteral(", did animate: ");
					defaultInterpolatedStringHandler.AppendFormatted<bool>(animate);
					Logger.LogPrivate(defaultInterpolatedStringHandler.ToStringAndClear(), "EventLog", false);
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(35, 2);
					defaultInterpolatedStringHandler2.AppendFormatted(__instance.Data.PlayerName);
					defaultInterpolatedStringHandler2.AppendLiteral(" Has Un-Shapeshifted, did animate: ");
					defaultInterpolatedStringHandler2.AppendFormatted<bool>(animate);
					Logger.LogPrivate(defaultInterpolatedStringHandler2.ToStringAndClear(), "EventLog", false);
				}
				HostManager.SyncNames(NameSyncType.Gameplay, 0.2f, 30);
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000083DA File Offset: 0x000065DA
		[HarmonyPatch("CompleteTask")]
		[HarmonyPostfix]
		private static void CompleteTask_Postfix(PlayerControl __instance)
		{
			HostManager.SyncNames(NameSyncType.Gameplay);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000083E4 File Offset: 0x000065E4
		[HarmonyPatch("StartMeeting")]
		[HarmonyPrefix]
		private static void StartMeeting_Prefix(PlayerControl __instance)
		{
			HostManager.SyncNames(NameSyncType.Meeting);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000083F0 File Offset: 0x000065F0
		[HarmonyPatch("SetRoleInvisibility")]
		[HarmonyPostfix]
		private static void SetRoleInvisibility_Postfix(PlayerControl __instance, bool isActive, bool shouldAnimate)
		{
			if (isActive)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 2);
				defaultInterpolatedStringHandler.AppendFormatted(__instance.Data.PlayerName);
				defaultInterpolatedStringHandler.AppendLiteral(" Has Vanished as Phantom, did animate: ");
				defaultInterpolatedStringHandler.AppendFormatted<bool>(shouldAnimate);
				Logger.LogPrivate(defaultInterpolatedStringHandler.ToStringAndClear(), "EventLog", false);
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 2);
				defaultInterpolatedStringHandler.AppendFormatted(__instance.Data.PlayerName);
				defaultInterpolatedStringHandler.AppendLiteral(" Has Appeared as Phantom, did animate: ");
				defaultInterpolatedStringHandler.AppendFormatted<bool>(shouldAnimate);
				Logger.LogPrivate(defaultInterpolatedStringHandler.ToStringAndClear(), "EventLog", false);
			}
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00008494 File Offset: 0x00006694
		[HarmonyPatch("SetName")]
		[HarmonyPostfix]
		private static void SetName_Postfix(PlayerControl __instance, string playerName)
		{
			__instance.BetterDataWait(delegate(ExtendedPlayerInfo data)
			{
				data.NameSetAsLast = playerName;
			});
		}
	}
}
