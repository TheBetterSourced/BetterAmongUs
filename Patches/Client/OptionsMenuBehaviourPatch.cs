using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Configuration;
using BetterAmongUs.Data;
using BetterAmongUs.Helpers;
using BetterAmongUs.Managers;
using BetterAmongUs.Modules;
using BetterAmongUs.Mono;
using BetterAmongUs.Patches.Gameplay.UI.Chat;
using HarmonyLib;
using UnityEngine;

namespace BetterAmongUs.Patches.Client
{
	// Token: 0x02000037 RID: 55
	
	
	[HarmonyPatch(typeof(OptionsMenuBehaviour))]
	internal static class OptionsMenuBehaviourPatch
	{
		// Token: 0x060000B0 RID: 176 RVA: 0x00009020 File Offset: 0x00007220
		[HarmonyPatch("Start")]
		[HarmonyPrefix]
		private static void Start_Postfix(OptionsMenuBehaviour __instance)
		{
			bool flag = __instance.DisableMouseMovement == null;
			if (!flag)
			{
				bool flag2 = OptionsMenuBehaviourPatch.AntiCheat == null || OptionsMenuBehaviourPatch.AntiCheat.ToggleButton == null;
				if (flag2)
				{
					OptionsMenuBehaviourPatch.AntiCheat = ClientOptionItem.Create(Translator.GetString("BetterOption.AntiCheat", null, false, true, false), BAUPlugin.AntiCheat, __instance, null, null, true);
				}
				bool flag3 = OptionsMenuBehaviourPatch.SendBetterRpc == null || OptionsMenuBehaviourPatch.SendBetterRpc.ToggleButton == null;
				if (flag3)
				{
					string @string = Translator.GetString("BetterOption.SendBetterRpc", null, false, true, false);
					ConfigEntry<bool> sendBetterRpc = BAUPlugin.SendBetterRpc;
					Action additionalOnClickAction = new Action(OptionsMenuBehaviourPatch._SendBetterRpcToggle);
					OptionsMenuBehaviourPatch.SendBetterRpc = ClientOptionItem.Create(@string, sendBetterRpc, __instance, additionalOnClickAction, null, true);
				}
				bool flag4 = OptionsMenuBehaviourPatch.BetterNotifications == null || OptionsMenuBehaviourPatch.BetterNotifications.ToggleButton == null;
				if (flag4)
				{
					string string2 = Translator.GetString("BetterOption.BetterNotifications", null, false, true, false);
					ConfigEntry<bool> betterNotifications = BAUPlugin.BetterNotifications;
					Action additionalOnClickAction2 = new Action(OptionsMenuBehaviourPatch._BetterNotificationsToggle);
					OptionsMenuBehaviourPatch.BetterNotifications = ClientOptionItem.Create(string2, betterNotifications, __instance, additionalOnClickAction2, null, true);
				}
				bool flag5 = OptionsMenuBehaviourPatch.ForceOwnLanguage == null || OptionsMenuBehaviourPatch.ForceOwnLanguage.ToggleButton == null;
				if (flag5)
				{
					OptionsMenuBehaviourPatch.ForceOwnLanguage = ClientOptionItem.Create(Translator.GetString("BetterOption.ForceOwnLanguage", null, false, true, false), BAUPlugin.ForceOwnLanguage, __instance, null, null, true);
				}
				bool flag6 = OptionsMenuBehaviourPatch.ChatDarkMode == null || OptionsMenuBehaviourPatch.ChatDarkMode.ToggleButton == null;
				if (flag6)
				{
					string string3 = Translator.GetString("BetterOption.ChatDarkMode", null, false, true, false);
					ConfigEntry<bool> chatDarkMode = BAUPlugin.ChatDarkMode;
					Action additionalOnClickAction3 = new Action(OptionsMenuBehaviourPatch._ChatDarkModeToggle);
					OptionsMenuBehaviourPatch.ChatDarkMode = ClientOptionItem.Create(string3, chatDarkMode, __instance, additionalOnClickAction3, null, true);
				}
				bool flag7 = OptionsMenuBehaviourPatch.ChatInGameplay == null || OptionsMenuBehaviourPatch.ChatInGameplay.ToggleButton == null;
				if (flag7)
				{
					OptionsMenuBehaviourPatch.ChatInGameplay = ClientOptionItem.Create(Translator.GetString("BetterOption.ChatInGame", null, false, true, false), BAUPlugin.ChatInGameplay, __instance, null, null, true);
				}
				bool flag8 = OptionsMenuBehaviourPatch.LobbyPlayerInfo == null || OptionsMenuBehaviourPatch.LobbyPlayerInfo.ToggleButton == null;
				if (flag8)
				{
					OptionsMenuBehaviourPatch.LobbyPlayerInfo = ClientOptionItem.Create(Translator.GetString("BetterOption.LobbyInfo", null, false, true, false), BAUPlugin.LobbyPlayerInfo, __instance, null, null, true);
				}
				bool flag9 = OptionsMenuBehaviourPatch.DisableLobbyTheme == null || OptionsMenuBehaviourPatch.DisableLobbyTheme.ToggleButton == null;
				if (flag9)
				{
					string string4 = Translator.GetString("BetterOption.LobbyTheme", null, false, true, false);
					ConfigEntry<bool> disableLobbyTheme = BAUPlugin.DisableLobbyTheme;
					Action additionalOnClickAction4 = new Action(OptionsMenuBehaviourPatch._DisableLobbyThemeButtonToggle);
					OptionsMenuBehaviourPatch.DisableLobbyTheme = ClientOptionItem.Create(string4, disableLobbyTheme, __instance, additionalOnClickAction4, null, true);
				}
				bool flag10 = OptionsMenuBehaviourPatch.UnlockFPS == null || OptionsMenuBehaviourPatch.UnlockFPS.ToggleButton == null;
				if (flag10)
				{
					string string5 = Translator.GetString("BetterOption.UnlockFPS", null, false, true, false);
					ConfigEntry<bool> unlockFPS = BAUPlugin.UnlockFPS;
					Action additionalOnClickAction5 = new Action(OptionsMenuBehaviourPatch._UnlockFPSButtonToggle);
					OptionsMenuBehaviourPatch.UnlockFPS = ClientOptionItem.Create(string5, unlockFPS, __instance, additionalOnClickAction5, null, true);
				}
				bool flag11 = OptionsMenuBehaviourPatch.ShowFPS == null || OptionsMenuBehaviourPatch.ShowFPS.ToggleButton == null;
				if (flag11)
				{
					OptionsMenuBehaviourPatch.ShowFPS = ClientOptionItem.Create(Translator.GetString("BetterOption.ShowFPS", null, false, true, false), BAUPlugin.ShowFPS, __instance, null, null, true);
				}
				bool flag12 = OptionsMenuBehaviourPatch.OpenSaveData == null || OptionsMenuBehaviourPatch.OpenSaveData.ToggleButton == null;
				if (flag12)
				{
					string string6 = Translator.GetString("BetterOption.SaveData", null, false, true, false);
					ConfigEntry<bool> config = null;
					Action additionalOnClickAction6 = new Action(OptionsMenuBehaviourPatch._OpenSaveDataButtonToggle);
					OptionsMenuBehaviourPatch.OpenSaveData = ClientOptionItem.Create(string6, config, __instance, additionalOnClickAction6, null, false);
				}
				bool flag13 = OptionsMenuBehaviourPatch.SwitchToVanilla == null || OptionsMenuBehaviourPatch.SwitchToVanilla.ToggleButton == null;
				if (flag13)
				{
					string title = Translator.GetString("BetterOption.ToVanilla", null, false, true, false);
					string title2 = title;
					ConfigEntry<bool> config2 = null;
					Action additionalOnClickAction7 = new Action(OptionsMenuBehaviourPatch._SwitchToVanillaButtonToggle);
					OptionsMenuBehaviourPatch.SwitchToVanilla = ClientOptionItem.Create(title2, config2, __instance, additionalOnClickAction7, () => !OptionsMenuBehaviourPatch._toggleCheckInGame(title), false);
				}
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00009488 File Offset: 0x00007688
		[HarmonyPatch("Close")]
		[HarmonyPrefix]
		private static void Close_Postfix()
		{
			SpriteRenderer customBackground = ClientOptionItem.CustomBackground;
			bool flag = customBackground == null;
			if (!flag)
			{
				customBackground.gameObject.SetActive(false);
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x000094B8 File Offset: 0x000076B8
		[CompilerGenerated]
		internal static bool _toggleCheckInGamePlay(string buttonName)
		{
			bool flag = (GameState.IsInGame && !GameState.IsLobby) || GameState.IsFreePlay;
			bool flag2 = flag;
			if (flag2)
			{
				BetterNotificationManager.Notify("Unable to toggle '" + buttonName + "' while in gameplay!", 2.5f);
			}
			return flag;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00009504 File Offset: 0x00007704
		[CompilerGenerated]
		internal static bool _toggleCheckInGame(string buttonName)
		{
			bool isInGame = GameState.IsInGame;
			bool flag = isInGame;
			if (flag)
			{
				BetterNotificationManager.Notify("Unable to toggle '" + buttonName + "' while in game!", 2.5f);
			}
			return isInGame;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00009540 File Offset: 0x00007740
		[CompilerGenerated]
		internal static void _SendBetterRpcToggle()
		{
			bool isInGame = GameState.IsInGame;
			if (isInGame)
			{
				foreach (PlayerControl player in BAUPlugin.AllPlayerControls)
				{
					bool flag = !player.IsLocalPlayer();
					if (flag)
					{
						player.BetterData().HandshakeHandler.ResendSecretToPlayer();
					}
				}
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000095BC File Offset: 0x000077BC
		[CompilerGenerated]
		internal static void _BetterNotificationsToggle()
		{
			BetterNotificationManager.NotifyQueue.Clear();
			BetterNotificationManager.showTime = 0f;
			BetterNotificationManager.Notifying = false;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000095DA File Offset: 0x000077DA
		[CompilerGenerated]
		internal static void _ChatDarkModeToggle()
		{
			ChatPatch.ChatControllerPatch.SetChatTheme();
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000095E4 File Offset: 0x000077E4
		[CompilerGenerated]
		internal static void _DisableLobbyThemeButtonToggle()
		{
			bool flag = GameState.IsLobby && !BAUPlugin.DisableLobbyTheme.Value;
			if (flag)
			{
				SoundManager.instance.CrossFadeSound("MapTheme", LobbyBehaviour.Instance.MapTheme, 0.5f, 1.5f);
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00009633 File Offset: 0x00007833
		[CompilerGenerated]
		internal static void _UnlockFPSButtonToggle()
		{
			Application.targetFrameRate = (BAUPlugin.UnlockFPS.Value ? 165 : 60);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00009654 File Offset: 0x00007854
		[CompilerGenerated]
		internal static void _OpenSaveDataButtonToggle()
		{
			bool flag = File.Exists(BetterDataManager.dataPath);
			if (flag)
			{
				Process.Start(new ProcessStartInfo
				{
					FileName = BetterDataManager.dataPath,
					UseShellExecute = true,
					Verb = "open"
				});
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000969D File Offset: 0x0000789D
		[CompilerGenerated]
		internal static void _SwitchToVanillaButtonToggle()
		{
			ConsoleManager.DetachConsole();
			BetterNotificationManager.BAUNotificationManagerObj.DestroyObj();
			Harmony.UnpatchAll();
			DestroyableSingleton<ModManager>.Instance.ModStamp.gameObject.SetActive(false);
			SceneChanger.ChangeScene("MainMenu");
		}

		// Token: 0x04000057 RID: 87
		private static ClientOptionItem AntiCheat;

		// Token: 0x04000058 RID: 88
		private static ClientOptionItem SendBetterRpc;

		// Token: 0x04000059 RID: 89
		private static ClientOptionItem BetterNotifications;

		// Token: 0x0400005A RID: 90
		private static ClientOptionItem ForceOwnLanguage;

		// Token: 0x0400005B RID: 91
		private static ClientOptionItem ChatDarkMode;

		// Token: 0x0400005C RID: 92
		private static ClientOptionItem ChatInGameplay;

		// Token: 0x0400005D RID: 93
		private static ClientOptionItem LobbyPlayerInfo;

		// Token: 0x0400005E RID: 94
		private static ClientOptionItem DisableLobbyTheme;

		// Token: 0x0400005F RID: 95
		private static ClientOptionItem UnlockFPS;

		// Token: 0x04000060 RID: 96
		private static ClientOptionItem ShowFPS;

		// Token: 0x04000061 RID: 97
		private static ClientOptionItem OpenSaveData;

		// Token: 0x04000062 RID: 98
		private static ClientOptionItem SwitchToVanilla;

	}
}
