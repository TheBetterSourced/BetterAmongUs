using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using BetterAmongUs.Data;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Structs;
using BetterAmongUs.Modules;
using BetterAmongUs.Mono;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace BetterAmongUs.Patches.Gameplay.UI.Chat
{
	// Token: 0x02000027 RID: 39
	
	
	internal static class ChatPatch
	{
		// Token: 0x0600008C RID: 140 RVA: 0x00007844 File Offset: 0x00005A44
		internal static void ClearChat()
		{
			bool flag = !DestroyableSingleton<HudManager>.InstanceExists;
			if (!flag)
			{
				DestroyableSingleton<HudManager>.Instance.Chat.chatBubblePool.ReclaimAll();
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00007878 File Offset: 0x00005A78
		internal static void ClearPlayerChats()
		{
			bool flag = !DestroyableSingleton<HudManager>.InstanceExists;
			if (!flag)
			{
				foreach (PoolableBehavior poolableBehavior in DestroyableSingleton<HudManager>.Instance.Chat.chatBubblePool.activeChildren.ToArray())
				{
					ChatBubble component = poolableBehavior.GetComponent<ChatBubble>();
					bool flag2 = component != null && !component.NameText.text.EndsWith("<size=0%>IsCommand</size>");
					if (flag2)
					{
						DestroyableSingleton<HudManager>.Instance.Chat.chatBubblePool.Reclaim(component);
					}
				}
				DestroyableSingleton<HudManager>.Instance.Chat.AlignAllBubbles();
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00007944 File Offset: 0x00005B44
		internal static void ClearCommands()
		{
			bool flag = !DestroyableSingleton<HudManager>.InstanceExists;
			if (!flag)
			{
				foreach (PoolableBehavior poolableBehavior in DestroyableSingleton<HudManager>.Instance.Chat.chatBubblePool.activeChildren.ToArray())
				{
					ChatBubble component = poolableBehavior.GetComponent<ChatBubble>();
					bool flag2 = component != null && component.NameText.text.EndsWith("<size=0%>IsCommand</size>");
					if (flag2)
					{
						DestroyableSingleton<HudManager>.Instance.Chat.chatBubblePool.Reclaim(component);
					}
				}
				DestroyableSingleton<HudManager>.Instance.Chat.AlignAllBubbles();
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00007A0C File Offset: 0x00005C0C
		private static Color GetCharColor(int length, Color color)
		{
			Color[] colors = new Color[]
			{
				Color.green,
				Color.yellow,
				Color.red
			};
			ValueTuple<float, float> lerpRange = new ValueTuple<float, float>(0f, 117f);
			return colors.LerpColor(lerpRange, (float)length, false);
		}

		// Token: 0x0400004E RID: 78
		internal static List<string> ChatHistory = new List<string>();

		// Token: 0x0400004F RID: 79
		internal static int CurrentHistorySelection = -1;

		// Token: 0x04000050 RID: 80
		internal const string CommandPostfixName = "<size=0%>IsCommand</size>";

		// Token: 0x0200010B RID: 267
		
		[HarmonyPatch(typeof(ChatController))]
		internal class ChatControllerPatch
		{
			// Token: 0x060005F8 RID: 1528 RVA: 0x000224A5 File Offset: 0x000206A5
			[HarmonyPatch("Toggle")]
			[HarmonyPostfix]
			private static void Toggle_Postfix()
			{
				ChatPatch.ChatControllerPatch.SetChatTheme();
			}

			// Token: 0x060005F9 RID: 1529 RVA: 0x000224B0 File Offset: 0x000206B0
			[HarmonyPatch("Update")]
			[HarmonyPrefix]
			[HarmonyPriority(800)]
			private static void Update_Prefix(ChatController __instance)
			{
				bool value = BAUPlugin.ChatDarkMode.Value;
				if (value)
				{
					__instance.freeChatField.background.color = new Color32(40, 40, 40, byte.MaxValue);
					StringExtensions.Color(__instance.freeChatField.textArea.compoText, Color.white);
					__instance.freeChatField.textArea.outputText.color = Color.white;
				}
				else
				{
					__instance.freeChatField.background.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
					StringExtensions.Color(__instance.freeChatField.textArea.compoText, Color.black);
					__instance.freeChatField.textArea.outputText.color = Color.black;
				}
				bool flag = (Input.GetKey((KeyCode)306) || Input.GetKey((KeyCode)305)) && Input.GetKey((KeyCode)120);
				if (flag)
				{
					ClipboardHelper.PutClipboardString(__instance.freeChatField.textArea.text);
					__instance.freeChatField.textArea.SetText("", "");
				}
				bool flag2 = Input.GetKey((KeyCode)273) && ChatPatch.ChatHistory.Any<string>();
				if (flag2)
				{
					ChatPatch.CurrentHistorySelection = Mathf.Clamp(--ChatPatch.CurrentHistorySelection, 0, ChatPatch.ChatHistory.Count - 1);
					__instance.freeChatField.textArea.SetText(ChatPatch.ChatHistory[ChatPatch.CurrentHistorySelection], "");
				}
				bool flag3 = Input.GetKey((KeyCode)274) && ChatPatch.ChatHistory.Any<string>();
				if (flag3)
				{
					ChatPatch.CurrentHistorySelection++;
					bool flag4 = ChatPatch.CurrentHistorySelection < ChatPatch.ChatHistory.Count;
					if (flag4)
					{
						__instance.freeChatField.textArea.SetText(ChatPatch.ChatHistory[ChatPatch.CurrentHistorySelection], "");
					}
					else
					{
						__instance.freeChatField.textArea.SetText("", "");
					}
				}
			}

			// Token: 0x060005FA RID: 1530 RVA: 0x000226DC File Offset: 0x000208DC
			[HarmonyPatch("AddChat")]
			[HarmonyPostfix]
			private static void AddChat_Postfix(ChatController __instance, PlayerControl sourcePlayer, string chatText)
			{
				bool flag = sourcePlayer.IsAlive() || !PlayerControl.LocalPlayer.IsAlive();
				if (flag)
				{
					Logger.Log(sourcePlayer.Data.PlayerName + " -> " + chatText, "ChatLog", true, System.ConsoleColor.White, false);
				}
				else
				{
					Logger.LogPrivate(sourcePlayer.Data.PlayerName + " -> " + chatText, "ChatLog", false);
				}
			}

			// Token: 0x060005FB RID: 1531 RVA: 0x00022750 File Offset: 0x00020950
			[HarmonyPatch("SetChatBubbleName")]
			[HarmonyPostfix]
			private static void SetChatBubbleName_Postfix(ChatController __instance, ChatBubble bubble, NetworkedPlayerInfo playerInfo, bool isDead, bool didVote)
			{
				if (!didVote)
				{
					StringBuilder stringBuilder = new StringBuilder();
					StringBuilder stringBuilder2 = new StringBuilder();
					PlayerControl sourcePlayer = playerInfo.Object;
					Utils.GetHashPuid(sourcePlayer);
					string friendCode = playerInfo.FriendCode;
					ExtendedPlayerInfo extendedPlayerInfo = playerInfo.BetterData();
					string text = ((extendedPlayerInfo != null) ? extendedPlayerInfo.RealName : null) ?? "???";
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 2);
					defaultInterpolatedStringHandler.AppendLiteral("<size=75%><color=");
					defaultInterpolatedStringHandler.AppendFormatted(sourcePlayer.GetTeamHexColor());
					defaultInterpolatedStringHandler.AppendLiteral(">");
					defaultInterpolatedStringHandler.AppendFormatted(sourcePlayer.GetRoleName());
					defaultInterpolatedStringHandler.AppendLiteral("</color></size>+++");
					string value = defaultInterpolatedStringHandler.ToStringAndClear();
					bool flag = GameState.IsLobby && !GameState.IsFreePlay;
					if (flag)
					{
						value = "";
						bool flag2 = sourcePlayer.IsDev();
						if (flag2)
						{
							stringBuilder.Append("<color=#0088ff>Dev</color>+++");
						}
						bool flag3 = sourcePlayer.IsLocalPlayer() || sourcePlayer.BetterData().IsBetterUser;
						if (flag3)
						{
							stringBuilder.AppendFormat("<color=#0dff00>{1}{0}</color>+++", Translator.GetString("Player.BetterUser", null, false, true, false), (sourcePlayer.BetterData().IsVerifiedBetterUser || sourcePlayer.IsLocalPlayer()) ? "✓ " : "");
						}
						bool flag4 = BetterDataManager.BetterDataFile.SickoData.Any((UserInfo info) => info.CheckPlayerData(sourcePlayer.Data));
						if (flag4)
						{
							StringBuilder stringBuilder3 = stringBuilder;
							StringBuilder stringBuilder4 = stringBuilder3;
							StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder3);
							appendInterpolatedStringHandler.AppendLiteral("<color=#00f583>");
							appendInterpolatedStringHandler.AppendFormatted(Translator.GetString("Player.SickoUser", null, false, true, false));
							appendInterpolatedStringHandler.AppendLiteral("</color>+++");
							stringBuilder4.Append(ref appendInterpolatedStringHandler);
						}
						else
						{
							bool flag5 = BetterDataManager.BetterDataFile.AUMData.Any((UserInfo info) => info.CheckPlayerData(sourcePlayer.Data));
							if (flag5)
							{
								StringBuilder stringBuilder5 = stringBuilder;
								StringBuilder stringBuilder6 = stringBuilder5;
								StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler2 = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder5);
								appendInterpolatedStringHandler2.AppendLiteral("<color=#4f0000>");
								appendInterpolatedStringHandler2.AppendFormatted(Translator.GetString("Player.AUMUser", null, false, true, false));
								appendInterpolatedStringHandler2.AppendLiteral("</color>+++");
								stringBuilder6.Append(ref appendInterpolatedStringHandler2);
							}
							else
							{
								bool flag6 = BetterDataManager.BetterDataFile.KNData.Any((UserInfo info) => info.CheckPlayerData(sourcePlayer.Data));
								if (flag6)
								{
									StringBuilder stringBuilder7 = stringBuilder;
									StringBuilder stringBuilder8 = stringBuilder7;
									StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler3 = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder7);
									appendInterpolatedStringHandler3.AppendLiteral("<color=#8731e7>");
									appendInterpolatedStringHandler3.AppendFormatted(Translator.GetString("Player.KNUser", null, false, true, false));
									appendInterpolatedStringHandler3.AppendLiteral("</color>+++");
									stringBuilder8.Append(ref appendInterpolatedStringHandler3);
								}
								else
								{
									bool flag7 = BetterDataManager.BetterDataFile.CheatData.Any((UserInfo info) => info.CheckPlayerData(sourcePlayer.Data));
									if (flag7)
									{
										StringBuilder stringBuilder9 = stringBuilder;
										StringBuilder stringBuilder10 = stringBuilder9;
										StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler4 = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder9);
										appendInterpolatedStringHandler4.AppendLiteral("<color=#fc0000>");
										appendInterpolatedStringHandler4.AppendFormatted(Translator.GetString("Player.KnownCheater", null, false, true, false));
										appendInterpolatedStringHandler4.AppendLiteral("</color>+++");
										stringBuilder10.Append(ref appendInterpolatedStringHandler4);
									}
								}
							}
						}
					}
					bool flag8 = !sourcePlayer.IsImpostorTeammate() && PlayerControl.LocalPlayer.IsAlive() && !sourcePlayer.IsLocalPlayer();
					if (flag8)
					{
						value = "";
					}
					bool flag9 = (PlayerControl.LocalPlayer.Is((AmongUs.GameOptions.RoleTypes)4) && !sourcePlayer.IsAlive()) || !PlayerControl.LocalPlayer.Is((AmongUs.GameOptions.RoleTypes)4);
					if (flag9)
					{
						stringBuilder.Append(value);
					}
					stringBuilder2.Append("<size=75%>");
					for (int i = 0; i < stringBuilder.ToString().Split("+++", StringSplitOptions.None).Length; i++)
					{
						bool flag10 = !string.IsNullOrEmpty(stringBuilder.ToString().Split("+++", StringSplitOptions.None)[i]);
						if (flag10)
						{
							bool flag11 = i < stringBuilder.ToString().Split("+++", StringSplitOptions.None).Length;
							if (flag11)
							{
								stringBuilder2.Append(stringBuilder.ToString().Split("+++", StringSplitOptions.None)[i]);
							}
							bool flag12 = i != stringBuilder.ToString().Split("+++", StringSplitOptions.None).Length - 2;
							if (flag12)
							{
								stringBuilder2.Append(" - ");
							}
						}
					}
					stringBuilder2.Append("</size>");
					bool flag13 = sourcePlayer.IsLocalPlayer();
					if (flag13)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
						defaultInterpolatedStringHandler.AppendFormatted<StringBuilder>(stringBuilder2);
						defaultInterpolatedStringHandler.AppendLiteral(" ");
						text = defaultInterpolatedStringHandler.ToStringAndClear() + text;
					}
					else
					{
						string str = text;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
						defaultInterpolatedStringHandler.AppendLiteral(" ");
						defaultInterpolatedStringHandler.AppendFormatted<StringBuilder>(stringBuilder2);
						text = str + defaultInterpolatedStringHandler.ToStringAndClear();
					}
					bubble.NameText.SetText(text, true);
				}
			}

			// Token: 0x060005FC RID: 1532 RVA: 0x00022C73 File Offset: 0x00020E73
			[HarmonyPatch("GetPooledBubble")]
			[HarmonyPostfix]
			private static void GetPooledBubble_Postfix(ChatController __instance, ChatBubble __result)
			{
				ChatPatch.ChatControllerPatch.SetChatPoolTheme(__result);
			}

			// Token: 0x060005FD RID: 1533 RVA: 0x00022C80 File Offset: 0x00020E80
			internal static void SetChatTheme()
			{
				ChatController chat = DestroyableSingleton<HudManager>.Instance.Chat;
				bool value = BAUPlugin.ChatDarkMode.Value;
				if (value)
				{
					chat.quickChatField.background.color = new Color32(40, 40, 40, byte.MaxValue);
					chat.quickChatField.text.color = Color.white;
					chat.quickChatButton.transform.Find("QuickChatIcon").GetComponent<SpriteRenderer>().color = new Color(0.5f, 0.5f, 0.5f, 1f);
					chat.openKeyboardButton.transform.Find("OpenKeyboardIcon").GetComponent<SpriteRenderer>().color = new Color(0.5f, 0.5f, 0.5f, 1f);
				}
				else
				{
					chat.quickChatField.background.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
					chat.quickChatField.text.color = Color.black;
					chat.quickChatButton.transform.Find("QuickChatIcon").GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 1f);
					chat.openKeyboardButton.transform.Find("OpenKeyboardIcon").GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 1f);
				}
				foreach (ChatBubble chatPoolTheme in DestroyableSingleton<HudManager>.Instance.Chat.chatBubblePool.activeChildren.SelectIl2Cpp(( PoolableBehavior c) => c.GetComponent<ChatBubble>()))
				{
					ChatPatch.ChatControllerPatch.SetChatPoolTheme(chatPoolTheme);
				}
			}

			// Token: 0x060005FE RID: 1534 RVA: 0x00022E74 File Offset: 0x00021074
			internal static ChatBubble SetChatPoolTheme(ChatBubble asChatBubble)
			{
				bool value = BAUPlugin.ChatDarkMode.Value;
				if (value)
				{
					asChatBubble.transform.Find("ChatText (TMP)").GetComponentInChildren<TextMeshPro>(true).color = new Color(1f, 1f, 1f, 1f);
					asChatBubble.transform.Find("Background").GetComponentInChildren<SpriteRenderer>(true).color = new Color(0.15f, 0.15f, 0.15f, 1f);
					bool flag = asChatBubble.transform.Find("PoolablePlayer/xMark") != null && asChatBubble.transform.Find("PoolablePlayer/xMark").GetComponentInChildren<SpriteRenderer>(true).enabled;
					if (flag)
					{
						asChatBubble.transform.Find("Background").GetComponentInChildren<SpriteRenderer>(true).color = new Color(0.15f, 0.15f, 0.15f, 0.5f);
					}
				}
				else
				{
					asChatBubble.transform.Find("ChatText (TMP)").GetComponentInChildren<TextMeshPro>(true).color = new Color(0f, 0f, 0f, 1f);
					asChatBubble.transform.Find("Background").GetComponentInChildren<SpriteRenderer>(true).color = new Color(1f, 1f, 1f, 1f);
					bool flag2 = asChatBubble.transform.Find("PoolablePlayer/xMark") != null && asChatBubble.transform.Find("PoolablePlayer/xMark").GetComponentInChildren<SpriteRenderer>(true).enabled;
					if (flag2)
					{
						asChatBubble.transform.Find("Background").GetComponentInChildren<SpriteRenderer>(true).color = new Color(1f, 1f, 1f, 0.5f);
					}
				}
				return asChatBubble;
			}
		}

		// Token: 0x0200010C RID: 268
		
		[HarmonyPatch(typeof(FreeChatInputField))]
		internal static class FreeChatInputFieldPatch
		{
			// Token: 0x06000600 RID: 1536 RVA: 0x00023060 File Offset: 0x00021260
			[HarmonyPatch("Awake")]
			[HarmonyPostfix]
			private static void Awake_Postfix(FreeChatInputField __instance)
			{
				__instance.textArea.allowAllCharacters = true;
				__instance.textArea.AllowSymbols = true;
				__instance.textArea.AllowPaste = true;
				__instance.textArea.AllowEmail = true;
				__instance.textArea.characterLimit = 118;
				__instance.charCountText.text = "0/118";
			}

			// Token: 0x06000601 RID: 1537 RVA: 0x000230C4 File Offset: 0x000212C4
			[HarmonyPatch("UpdateCharCount")]
			[HarmonyPostfix]
			private static void UpdateCharCount_Postfix(FreeChatInputField __instance)
			{
				int length = __instance.textArea.text.Length;
				__instance.charCountText.text = string.Format("{0}/118", length);
				__instance.charCountText.color = ChatPatch.GetCharColor(length, Color.white);
			}
		}
	}
}
