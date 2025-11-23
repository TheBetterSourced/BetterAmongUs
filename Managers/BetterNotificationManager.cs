using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BetterAmongUs.Data;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Structs;
using BetterAmongUs.Modules;
using BetterAmongUs.Mono;
using BetterAmongUs.Patches.Gameplay.UI.Settings;
using Cpp2IL.Core.Extensions;
using TMPro;
using UnityEngine;

namespace BetterAmongUs.Managers
{
	// Token: 0x020000A5 RID: 165
	
	
	internal class BetterNotificationManager
	{
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x000149E8 File Offset: 0x00012BE8
		internal static TextMeshPro TextArea
		{
			get
			{
				return BetterNotificationManager.BAUNotificationManagerObj.transform.Find("Sizer/ChatText (TMP)").GetComponent<TextMeshPro>();
			}
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00014A14 File Offset: 0x00012C14
		internal static void Notify(string text, float Time = 5f)
		{
			bool flag = !BAUPlugin.BetterNotifications.Value;
			if (!flag)
			{
				bool flag2 = BetterNotificationManager.BAUNotificationManagerObj != null;
				if (flag2)
				{
					bool notifying = BetterNotificationManager.Notifying;
					if (notifying)
					{
						bool flag3 = text == BetterNotificationManager.BAUNotificationManagerObj.transform.Find("Sizer/ChatText (TMP)").GetComponent<TextMeshPro>().text;
						if (!flag3)
						{
							BetterNotificationManager.NotifyQueue[text] = Time;
						}
					}
					else
					{
						BetterNotificationManager.showTime = Time;
						BetterNotificationManager.BAUNotificationManagerObj.SetActive(true);
						BetterNotificationManager.NameText.text = "<color=#00ff44>" + Translator.GetString("SystemNotification", null, false, true, false) + "</color>";
						BetterNotificationManager.TextArea.text = text;
						SoundManager.Instance.PlaySound(DestroyableSingleton<HudManager>.Instance.TaskCompleteSound, false, 1f, null);
						BetterNotificationManager.Notifying = true;
					}
				}
			}
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00014AFC File Offset: 0x00012CFC
		internal static bool NotifyCheat(PlayerControl player, string reason, string newText = "", bool kickPlayer = true, bool forceBan = false)
		{
			bool flag = !player.IsCheater();
			if (flag)
			{
				PlayerControl player2 = player;
				bool flag2 = !(((player2 != null) ? player2.Data : null) == null);
				if (flag2)
				{
					bool flag3 = player.IsLocalPlayer();
					if (flag3)
					{
						return false;
					}
					string text = reason;
					bool @bool = BetterGameSettings.CensorDetectionReason.GetBool();
					if (@bool)
					{
						text = MiscExtensions.Repeat(string.Concat('*'), reason.Length);
					}
					string @string = Translator.GetString("AntiCheat.PlayerDetected", null, false, true, false);
					string string2 = Translator.GetString("AntiCheat.UnauthorizedAction", null, false, true, false);
					string string3 = Translator.GetString("AntiCheat.ByAntiCheat", null, false, true, false);
					string string4 = Translator.GetString("AntiCheat.PlayerDetected", null, true, true, false);
					string string5 = Translator.GetString("AntiCheat.UnauthorizedAction", null, true, true, false);
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(58, 4);
					defaultInterpolatedStringHandler.AppendFormatted(@string);
					defaultInterpolatedStringHandler.AppendLiteral(": <color=#0097b5>");
					PlayerControl player3 = player;
					defaultInterpolatedStringHandler.AppendFormatted((player3 != null) ? player3.BetterData().RealName : null);
					defaultInterpolatedStringHandler.AppendLiteral("</color> ");
					defaultInterpolatedStringHandler.AppendFormatted(string2);
					defaultInterpolatedStringHandler.AppendLiteral(": <b><color=#fc0000>");
					defaultInterpolatedStringHandler.AppendFormatted(text);
					defaultInterpolatedStringHandler.AppendLiteral("</color></b>");
					string text2 = defaultInterpolatedStringHandler.ToStringAndClear();
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(58, 4);
					defaultInterpolatedStringHandler.AppendFormatted(string4);
					defaultInterpolatedStringHandler.AppendLiteral(": <color=#0097b5>");
					PlayerControl player4 = player;
					defaultInterpolatedStringHandler.AppendFormatted((player4 != null) ? player4.BetterData().RealName : null);
					defaultInterpolatedStringHandler.AppendLiteral("</color> ");
					defaultInterpolatedStringHandler.AppendFormatted(string5);
					defaultInterpolatedStringHandler.AppendLiteral(": <b><color=#fc0000>");
					defaultInterpolatedStringHandler.AppendFormatted(reason);
					defaultInterpolatedStringHandler.AppendLiteral("</color></b>");
					string text3 = defaultInterpolatedStringHandler.ToStringAndClear();
					bool flag4 = newText != "";
					if (flag4)
					{
						string[] array = new string[8];
						array[0] = @string;
						array[1] = ": <color=#0097b5>";
						int num = 2;
						PlayerControl player5 = player;
						array[num] = ((player5 != null) ? player5.BetterData().RealName : null);
						array[3] = "</color> ";
						array[4] = newText;
						array[5] = ": <b><color=#fc0000>";
						array[6] = text;
						array[7] = "</color></b>";
						text2 = string.Concat(array);
						string[] array2 = new string[8];
						array2[0] = string4;
						array2[1] = ": <color=#0097b5>";
						int num2 = 2;
						PlayerControl player6 = player;
						array2[num2] = ((player6 != null) ? player6.BetterData().RealName : null);
						array2[3] = "</color> ";
						array2[4] = newText;
						array2[5] = ": <b><color=#fc0000>";
						array2[6] = reason;
						array2[7] = "</color></b>";
						text3 = string.Concat(array2);
					}
					bool flag5 = !BetterDataManager.BetterDataFile.CheatData.Any((UserInfo info) => info.CheckPlayerData(player.Data));
					if (flag5)
					{
						HashSet<UserInfo> cheatData = BetterDataManager.BetterDataFile.CheatData;
						PlayerControl player7 = player;
						cheatData.Add(new UserInfo(((player7 != null) ? player7.BetterData().RealName : null) ?? player.Data.PlayerName, player.GetHashPuid(), player.Data.FriendCode, reason));
						BetterDataManager.BetterDataFile.Save();
						BetterNotificationManager.Notify(text2, 8f);
					}
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 4);
					defaultInterpolatedStringHandler.AppendFormatted(player.cosmetics.nameText.text);
					defaultInterpolatedStringHandler.AppendLiteral(" Info: ");
					defaultInterpolatedStringHandler.AppendFormatted(player.Data.PlayerName);
					defaultInterpolatedStringHandler.AppendLiteral(" - ");
					defaultInterpolatedStringHandler.AppendFormatted(player.Data.FriendCode);
					defaultInterpolatedStringHandler.AppendLiteral(" - ");
					defaultInterpolatedStringHandler.AppendFormatted(player.GetHashPuid());
					Logger.LogCheat(defaultInterpolatedStringHandler.ToStringAndClear(), "AntiCheat", false, true);
					Logger.LogCheat(Utils.RemoveHtmlText(text3), "AntiCheat", false, true);
					bool flag6 = GameState.IsHost && kickPlayer;
					if (flag6)
					{
						string setReasonInfo = string.Format(Translator.GetString("AntiCheat.KickMessage", null, false, true, false), string3, text);
						player.Kick(true, setReasonInfo, true, false, forceBan);
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00014FAC File Offset: 0x000131AC
		internal static void Update()
		{
			bool flag = BetterNotificationManager.BAUNotificationManagerObj != null;
			if (flag)
			{
				bool flag2 = !BetterNotificationManager.localCamera;
				if (flag2)
				{
					bool instanceExists = DestroyableSingleton<HudManager>.InstanceExists;
					if (instanceExists)
					{
						BetterNotificationManager.localCamera = DestroyableSingleton<HudManager>.Instance.GetComponentInChildren<Camera>();
					}
					else
					{
						BetterNotificationManager.localCamera = Camera.main;
					}
				}
				BetterNotificationManager.BAUNotificationManagerObj.transform.position = AspectPosition.ComputeWorldPosition(Camera.main, (AspectPosition.EdgeAlignments)4, new Vector3(-1.3f, 0.7f, BetterNotificationManager.localCamera.nearClipPlane + 0.1f));
				BetterNotificationManager.showTime -= Time.deltaTime;
				bool flag3 = BetterNotificationManager.showTime <= 0f && GameState.IsInGame;
				if (flag3)
				{
					BetterNotificationManager.BAUNotificationManagerObj.transform.Find("Sizer/ChatText (TMP)").GetComponent<TextMeshPro>().text = "";
					BetterNotificationManager.BAUNotificationManagerObj.SetActive(false);
					BetterNotificationManager.Notifying = false;
					BetterNotificationManager.CheckNotifyQueue();
				}
				bool flag4 = !GameState.IsInGame;
				if (flag4)
				{
					BetterNotificationManager.BAUNotificationManagerObj.SetActive(false);
					BetterNotificationManager.showTime = 0f;
				}
			}
		}

		// Token: 0x060002FD RID: 765 RVA: 0x000150D0 File Offset: 0x000132D0
		private static void CheckNotifyQueue()
		{
			bool flag = BetterNotificationManager.NotifyQueue.Any<KeyValuePair<string, float>>();
			if (flag)
			{
				string text = BetterNotificationManager.NotifyQueue.Keys.First<string>();
				float time = BetterNotificationManager.NotifyQueue[text];
				BetterNotificationManager.Notify(text, time);
				BetterNotificationManager.NotifyQueue.Remove(text);
			}
		}

		// Token: 0x0400010A RID: 266
		internal static GameObject BAUNotificationManagerObj;

		// Token: 0x0400010B RID: 267
		internal static TextMeshPro NameText;

		// Token: 0x0400010C RID: 268
		internal static Dictionary<string, float> NotifyQueue = new Dictionary<string, float>();

		// Token: 0x0400010D RID: 269
		internal static float showTime = 0f;

		// Token: 0x0400010E RID: 270
		private static Camera localCamera;

		// Token: 0x0400010F RID: 271
		internal static bool Notifying = false;
	}
}
