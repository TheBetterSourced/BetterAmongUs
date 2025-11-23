using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Enums;
using BetterAmongUs.Managers;
using BetterAmongUs.Modules;
using BetterAmongUs.Mono;
using BetterAmongUs.Patches.Gameplay.UI.Chat;
using HarmonyLib;
using UnityEngine;

namespace BetterAmongUs.Patches.Gameplay.UI
{
	// Token: 0x02000017 RID: 23
	
	
	[HarmonyPatch(typeof(MeetingHud))]
	internal static class MeetingHudPatch
	{
		// Token: 0x06000067 RID: 103 RVA: 0x00005AFC File Offset: 0x00003CFC
		[HarmonyPatch("Start")]
		[HarmonyPostfix]
		private static void Start_Postfix(MeetingHud __instance)
		{
			foreach (PlayerVoteArea playerVoteArea in __instance.playerStates)
			{
				PlayerControl player = Utils.PlayerFromPlayerId((int)playerVoteArea.TargetPlayerId);
				playerVoteArea.gameObject.AddComponent<MeetingInfoDisplay>().Init(player, playerVoteArea);
			}
			Logger.LogHeader("Meeting Has Started", "LogHeader", false, true);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00005B78 File Offset: 0x00003D78
		[HarmonyPatch("Update")]
		[HarmonyPostfix]
		private static void Update_Postfix(MeetingHud __instance)
		{
			MeetingHudPatch.timeOpen += Time.deltaTime;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00005B8C File Offset: 0x00003D8C
		[HarmonyPatch("Close")]
		[HarmonyPostfix]
		private static void Close_Postfix()
		{
			MeetingHudPatch.timeOpen = 0f;
			Logger.LogHeader("Meeting Has Ended", "LogHeader", false, true);
			bool flag = BAUPlugin.ChatInGameplay.Value && !GameState.IsFreePlay && PlayerControl.LocalPlayer.IsAlive();
			if (flag)
			{
				ChatPatch.ClearPlayerChats();
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00005BE2 File Offset: 0x00003DE2
		[HarmonyPatch("SetMasksEnabled")]
		[HarmonyPostfix]
		private static void SetMasksEnabled_Postfix(MeetingHud __instance)
		{
			HostManager.SyncNames(NameSyncType.Reset);
		}

		// Token: 0x0400002F RID: 47
		internal static float timeOpen;
	}
}
