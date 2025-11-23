using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Enums;
using BetterAmongUs.Managers;
using BetterAmongUs.Modules;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace BetterAmongUs.Patches.Managers
{
	// Token: 0x0200000E RID: 14
	
	
	[HarmonyPatch(typeof(HudManager))]
	internal static class HudManagerPatch
	{
		// Token: 0x06000054 RID: 84 RVA: 0x00004516 File Offset: 0x00002716
		[HarmonyPatch("CoShowIntro")]
		[HarmonyPostfix]
		private static void CoShowIntro_Postfix(HudManager __instance)
		{
			HostManager.SyncNames(NameSyncType.Gameplay, 0.25f, 20);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00004528 File Offset: 0x00002728
		[HarmonyPatch("Start")]
		[HarmonyPostfix]
		private static void Start_Postfix(HudManager __instance)
		{
			bool flag = BetterNotificationManager.BAUNotificationManagerObj == null;
			if (flag)
			{
				ChatNotification chatNotification = __instance.Chat.chatNotification;
				bool flag2 = chatNotification != null;
				if (flag2)
				{
					chatNotification.timeOnScreen = 1f;
					chatNotification.gameObject.SetActive(true);
					GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(chatNotification.gameObject);
					gameObject.name = "BAUNotification";
					gameObject.GetComponent<ChatNotification>().DestroyMono();
					GameObject.Find(gameObject.name + "/Sizer/PoolablePlayer").DestroyObj();
					GameObject.Find(gameObject.name + "/Sizer/ColorText").DestroyObj();
					gameObject.GetComponent<AspectPosition>().DistanceFromEdge = new Vector3(-1.57f, 5.3f, -15f);
					GameObject.Find(gameObject.name + "/Sizer/NameText").transform.localPosition = new Vector3(-3.3192f, -0.0105f);
					BetterNotificationManager.NameText = GameObject.Find(gameObject.name + "/Sizer/NameText").GetComponent<TextMeshPro>();
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
					BetterNotificationManager.BAUNotificationManagerObj = gameObject;
					gameObject.SetActive(false);
					chatNotification.timeOnScreen = 0f;
					chatNotification.gameObject.SetActive(false);
					BetterNotificationManager.TextArea.enableWordWrapping = true;
					BetterNotificationManager.TextArea.m_firstOverflowCharacterIndex = 0;
					BetterNotificationManager.TextArea.overflowMode = 0;
				}
			}
			new LateTask(delegate()
			{
				bool flag3 = !HudManagerPatch.HasBeenWelcomed && GameState.IsInGame && GameState.IsLobby && !GameState.IsFreePlay;
				if (flag3)
				{
					BetterNotificationManager.Notify("<b><color=#00751f>" + string.Format(Translator.GetString("WelcomeMsg.WelcomeToBAU", null, false, true, false), Translator.GetString("BetterAmongUs", null, false, true, false)) + "!</color></b>", 8f);
					Utils.AddChatPrivate(HudManagerPatch.WelcomeMessage, " ", false);
					HudManagerPatch.HasBeenWelcomed = true;
				}
			}, 1f, "HudManagerPatch Start", true);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000046CC File Offset: 0x000028CC
		[HarmonyPatch("Update")]
		[HarmonyPostfix]
		private static void Update_Postfix(HudManager __instance)
		{
			try
			{
				GameObject gameObject = GameObject.Find("GameStartManager");
				bool flag = gameObject != null;
				if (flag)
				{
					GameObjectExtensions.SetLocalY(gameObject.transform, -2.8f);
				}
				bool inGame = GameState.InGame;
				if (inGame)
				{
					bool flag2 = !BAUPlugin.ChatInGameplay.Value;
					if (flag2)
					{
						bool flag3 = !PlayerControl.LocalPlayer.IsAlive();
						if (flag3)
						{
							__instance.Chat.gameObject.SetActive(true);
						}
						else
						{
							bool flag4 = GameState.IsInGamePlay && !GameState.IsMeeting && !GameState.IsExilling;
							if (flag4)
							{
								__instance.Chat.gameObject.SetActive(false);
							}
						}
					}
					else
					{
						bool flag5 = __instance != null;
						if (flag5)
						{
							ChatController chat = __instance.Chat;
							bool? flag6 = (chat != null) ? new bool?(chat.gameObject.active) : null;
							bool flag7 = false;
							bool flag8 = flag6.GetValueOrDefault() == flag7 & flag6 != null;
							if (flag8)
							{
								__instance.Chat.gameObject.SetActive(true);
							}
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00004818 File Offset: 0x00002A18
		static HudManagerPatch()
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(95, 3);
			defaultInterpolatedStringHandler.AppendLiteral("<b><color=#00b530><size=125%><align=\"center\">");
			defaultInterpolatedStringHandler.AppendFormatted(string.Format(Translator.GetString("WelcomeMsg.WelcomeToBAU", null, false, true, false), Translator.GetString("BetterAmongUs", null, false, true, false)));
			defaultInterpolatedStringHandler.AppendLiteral("\n");
			defaultInterpolatedStringHandler.AppendFormatted(BAUPlugin.GetVersionText(false));
			defaultInterpolatedStringHandler.AppendLiteral("</size>\n");
			defaultInterpolatedStringHandler.AppendFormatted(Translator.GetString("WelcomeMsg.ThanksForDownloading", null, false, true, false));
			defaultInterpolatedStringHandler.AppendLiteral("</align></color></b>\n<size=120%> </size>\n");
			HudManagerPatch.WelcomeMessage = defaultInterpolatedStringHandler.ToStringAndClear() + string.Format(Translator.GetString("WelcomeMsg.BAUDescription1", null, false, true, false), Translator.GetString("bau", null, false, true, false), Translator.GetString("BetterOption.AntiCheat", null, false, true, false));
			HudManagerPatch.HasBeenWelcomed = false;
		}

		// Token: 0x04000029 RID: 41
		internal static string WelcomeMessage;

		// Token: 0x0400002A RID: 42
		private static bool HasBeenWelcomed;
	}
}
