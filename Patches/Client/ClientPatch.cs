using System;
using System.Collections;
using System.Linq;
using System.Runtime.CompilerServices;
using BepInEx.Unity.IL2CPP.Utils;
using BetterAmongUs.Data;
using BetterAmongUs.Helpers;
using BetterAmongUs.Managers;
using BetterAmongUs.Modules;
using BetterAmongUs.Network.Configs;
using BetterAmongUs.Patches.Gameplay.UI.Chat;
using BetterAmongUs.Patches.Gameplay.UI.Settings;
using HarmonyLib;
using InnerNet;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BetterAmongUs.Patches.Client
{
	// Token: 0x02000033 RID: 51
	internal static class ClientPatch
	{
		// Token: 0x02000118 RID: 280
		[HarmonyPatch(typeof(AccountTab))]
		internal static class AccountTabPatch
		{
			// Token: 0x0600061B RID: 1563 RVA: 0x00023697 File Offset: 0x00021897
			
			[HarmonyPatch("Awake")]
			[HarmonyPostfix]
			private static void Awake_Postfix(AccountTab __instance)
			{
				__instance.signInStatusComponent.friendsButton.SetUIColors(Array.Empty<string>());
			}
		}

		// Token: 0x02000119 RID: 281
		[HarmonyPatch(typeof(EOSManager))]
		internal static class EOSManagerPatch
		{
			// Token: 0x0600061C RID: 1564 RVA: 0x000236B0 File Offset: 0x000218B0
			[HarmonyPatch("EndFinalPartsOfLoginFlow")]
			[HarmonyPostfix]
			private static void EndFinalPartsOfLoginFlow_Postfix()
			{
				UserData.TrySetLocalData();
			}
		}

		// Token: 0x0200011A RID: 282
		[HarmonyPatch(typeof(SignInStatusComponent))]
		internal static class SignInStatusComponentPatch
		{
			// Token: 0x0600061D RID: 1565 RVA: 0x000236BC File Offset: 0x000218BC
			
			[HarmonyPatch("SetOnline")]
			[HarmonyPrefix]
			private static bool SetOnline_Prefix(SignInStatusComponent __instance)
			{
				string value = "<color=#ebbd34>----------------------------------------------------------------------------------------------</color>";
				bool flag = !FileChecker.HasShownWarning && FileChecker.HasUnauthorizedFileOrMod;
				if (flag)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(85, 4);
					defaultInterpolatedStringHandler.AppendFormatted(value);
					defaultInterpolatedStringHandler.AppendLiteral("\n<b><size=200%><#0DFF00>");
					defaultInterpolatedStringHandler.AppendFormatted(Translator.GetString("BetterAmongUs", null, false, true, false));
					defaultInterpolatedStringHandler.AppendLiteral("</color></size></b>\n<color=#757575><u><size=150%>");
					defaultInterpolatedStringHandler.AppendFormatted(FileChecker.WarningMsg);
					defaultInterpolatedStringHandler.AppendLiteral("</size></u>\n");
					defaultInterpolatedStringHandler.AppendFormatted(value);
					Utils.ShowPopUp(defaultInterpolatedStringHandler.ToStringAndClear(), false);
					FileChecker.HasShownWarning = true;
				}
				BannedUserData bannedUserData;
				bool flag2 = BannedUserData.CheckLocalBan(out bannedUserData);
				bool result;
				if (flag2)
				{
					__instance.statusSprite.sprite = __instance.guestSprite;
					__instance.glowSprite.sprite = __instance.guestGlow;
					__instance.statusSprite.color = Color.red;
					__instance.glowSprite.color = Color.red;
					__instance.friendsButton.SetActive(false);
					string reason = bannedUserData.Reason;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(137, 4);
					defaultInterpolatedStringHandler2.AppendFormatted(value);
					defaultInterpolatedStringHandler2.AppendLiteral("\n<b><size=200%><#0DFF00>");
					defaultInterpolatedStringHandler2.AppendFormatted(Translator.GetString("BetterAmongUs", null, false, true, false));
					defaultInterpolatedStringHandler2.AppendLiteral("</color></size></b>\n<color=#757575><u><size=150%><color=#8f0000>You have been banned\nReason: ");
					defaultInterpolatedStringHandler2.AppendFormatted(reason);
					defaultInterpolatedStringHandler2.AppendLiteral("</color></size></u>\n");
					defaultInterpolatedStringHandler2.AppendFormatted(value);
					Utils.ShowPopUp(defaultInterpolatedStringHandler2.ToStringAndClear(), false);
					result = false;
				}
				else
				{
					bool flag3 = BAUPlugin.MyData.IsDev();
					if (flag3)
					{
						__instance.statusSprite.sprite = __instance.guestSprite;
						__instance.glowSprite.sprite = __instance.guestGlow;
						__instance.statusSprite.color = Color.cyan;
						__instance.glowSprite.color = Color.cyan;
						__instance.friendsButton.SetActive(true);
						result = false;
					}
					else
					{
						string[] supportedAmongUsVersions = BAUPlugin.SupportedAmongUsVersions;
						Version v = new Version(BAUPlugin.AppVersion);
						Version version = new Version(supportedAmongUsVersions.First<string>());
						Version v2 = new Version(supportedAmongUsVersions.Last<string>());
						bool flag4 = v > version;
						if (flag4)
						{
							string value2 = "<b>" + supportedAmongUsVersions.First<string>() + "</b>";
							bool flag5 = version != v2;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3;
							if (flag5)
							{
								defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(17, 2);
								defaultInterpolatedStringHandler3.AppendLiteral("<b>");
								defaultInterpolatedStringHandler3.AppendFormatted(supportedAmongUsVersions.Last<string>());
								defaultInterpolatedStringHandler3.AppendLiteral("</b> - <b>");
								defaultInterpolatedStringHandler3.AppendFormatted(supportedAmongUsVersions.First<string>());
								defaultInterpolatedStringHandler3.AppendLiteral("</b>");
								value2 = defaultInterpolatedStringHandler3.ToStringAndClear();
							}
							defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(306, 3);
							defaultInterpolatedStringHandler3.AppendLiteral("<size=200%>-= <color=#ff2200><b>Warning</b></color> =-</size>\n\n");
							defaultInterpolatedStringHandler3.AppendLiteral("<size=125%><color=#0dff00>Better Among Us ");
							defaultInterpolatedStringHandler3.AppendFormatted(BAUPlugin.GetVersionText(false));
							defaultInterpolatedStringHandler3.AppendLiteral("</color>\nsupports <color=#4f92ff>Among Us ");
							defaultInterpolatedStringHandler3.AppendFormatted(value2);
							defaultInterpolatedStringHandler3.AppendLiteral("</color>,\n");
							defaultInterpolatedStringHandler3.AppendLiteral("<color=#4f92ff>Among Us <b>");
							defaultInterpolatedStringHandler3.AppendFormatted(BAUPlugin.AppVersion);
							defaultInterpolatedStringHandler3.AppendLiteral("</b></color> is above the supported versions!\n");
							defaultInterpolatedStringHandler3.AppendLiteral("<color=#ae1700>You may encounter minor to game breaking bugs.</color></size>");
							Utils.ShowPopUp(defaultInterpolatedStringHandler3.ToStringAndClear(), false);
						}
						else
						{
							bool flag6 = v < v2;
							if (flag6)
							{
								string value3 = "<b>" + supportedAmongUsVersions.First<string>() + "</b>";
								bool flag7 = version != v2;
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4;
								if (flag7)
								{
									defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(17, 2);
									defaultInterpolatedStringHandler4.AppendLiteral("<b>");
									defaultInterpolatedStringHandler4.AppendFormatted(supportedAmongUsVersions.Last<string>());
									defaultInterpolatedStringHandler4.AppendLiteral("</b> - <b>");
									defaultInterpolatedStringHandler4.AppendFormatted(supportedAmongUsVersions.First<string>());
									defaultInterpolatedStringHandler4.AppendLiteral("</b>");
									value3 = defaultInterpolatedStringHandler4.ToStringAndClear();
								}
								defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(306, 3);
								defaultInterpolatedStringHandler4.AppendLiteral("<size=200%>-= <color=#ff2200><b>Warning</b></color> =-</size>\n\n");
								defaultInterpolatedStringHandler4.AppendLiteral("<size=125%><color=#0dff00>Better Among Us ");
								defaultInterpolatedStringHandler4.AppendFormatted(BAUPlugin.GetVersionText(false));
								defaultInterpolatedStringHandler4.AppendLiteral("</color>\nsupports <color=#4f92ff>Among Us ");
								defaultInterpolatedStringHandler4.AppendFormatted(value3);
								defaultInterpolatedStringHandler4.AppendLiteral("</color>,\n");
								defaultInterpolatedStringHandler4.AppendLiteral("<color=#4f92ff>Among Us <b>");
								defaultInterpolatedStringHandler4.AppendFormatted(BAUPlugin.AppVersion);
								defaultInterpolatedStringHandler4.AppendLiteral("</b></color> is below the supported versions!\n");
								defaultInterpolatedStringHandler4.AppendLiteral("<color=#ae1700>You may encounter minor to game breaking bugs.</color></size>");
								Utils.ShowPopUp(defaultInterpolatedStringHandler4.ToStringAndClear(), false);
							}
						}
						result = true;
					}
				}
				return result;
			}
		}

		// Token: 0x0200011B RID: 283
		
		
		[HarmonyPatch(typeof(AmongUsClient))]
		internal static class AmongUsClientPatch
		{
			// Token: 0x0600061E RID: 1566 RVA: 0x00023B45 File Offset: 0x00021D45
			[HarmonyPatch("ExitGame")]
			[HarmonyPostfix]
			private static void ExitGame_Postfix([HarmonyArgument(0)] DisconnectReasons reason)
			{
				CustomLoadingBarManager.ToggleLoadingBar(false);
				Logger.Log("Client has left game for: " + Enum.GetName<DisconnectReasons>(reason), "AmongUsClientPatch", true, System.ConsoleColor.White, false);
			}

			// Token: 0x0600061F RID: 1567 RVA: 0x00023B70 File Offset: 0x00021D70
			[HarmonyPatch("OnGameEnd")]
			[HarmonyPrefix]
			private static void OnGameEnd_Prefix()
			{
				foreach (NetworkedPlayerInfo networkedPlayerInfo in GameData.Instance.AllPlayers)
				{
					UnityEngine.Object.DontDestroyOnLoad(networkedPlayerInfo.gameObject);
				}
				new LateTask(delegate()
				{
					foreach (NetworkedPlayerInfo networkedPlayerInfo2 in GameData.Instance.AllPlayers)
					{
						SceneManager.MoveGameObjectToScene(networkedPlayerInfo2.gameObject, SceneManager.GetActiveScene());
					}
				}, 0.6f, "No Name Task", false);
			}

			// Token: 0x06000620 RID: 1568 RVA: 0x00023BE0 File Offset: 0x00021DE0
			[HarmonyPatch("CoStartGame")]
			[HarmonyPostfix]
			private static void CoStartGame_Postfix(AmongUsClient __instance)
			{
				bool value = BAUPlugin.ChatInGameplay.Value;
				if (value)
				{
					ChatPatch.ClearChat();
				}
				MonoBehaviourExtensions.StartCoroutine(__instance, ClientPatch.AmongUsClientPatch.CoLoading());
			}

			// Token: 0x06000621 RID: 1569 RVA: 0x00023C10 File Offset: 0x00021E10
			private static IEnumerator CoLoading()
			{
				yield break;
			}

			// Token: 0x06000622 RID: 1570 RVA: 0x00023C18 File Offset: 0x00021E18
			private static IEnumerator CoLoadingHost()
			{
				yield break;
			}

			// Token: 0x06000623 RID: 1571 RVA: 0x00023C20 File Offset: 0x00021E20
			private static IEnumerator CoLoadingClient()
			{
				yield break;
			}
		}

		// Token: 0x0200011C RID: 284
		[HarmonyPatch(typeof(InnerNetClient))]
		internal static class InnerNetClientPatch
		{
			// Token: 0x06000624 RID: 1572 RVA: 0x00023C28 File Offset: 0x00021E28
			[HarmonyPatch("CanBan")]
			[HarmonyPrefix]
			private static bool CanBan_Prefix(ref bool __result)
			{
				__result = GameState.IsHost;
				return false;
			}

			// Token: 0x06000625 RID: 1573 RVA: 0x00023C44 File Offset: 0x00021E44
			[HarmonyPatch("CanKick")]
			[HarmonyPrefix]
			private static bool CanKick_Prefix(ref bool __result)
			{
				__result = (GameState.IsHost || (GameState.IsInGamePlay && (GameState.IsMeeting || GameState.IsExilling)));
				return false;
			}

			// Token: 0x06000626 RID: 1574 RVA: 0x00023C7C File Offset: 0x00021E7C
			[HarmonyPatch("KickPlayer")]
			[HarmonyPrefix]
			private static void KickPlayer_Prefix(ref int clientId, ref bool ban)
			{
				bool flag = ban && BetterGameSettings.UseBanPlayerList.GetBool();
				if (flag)
				{
					NetworkedPlayerInfo data = Utils.PlayerFromClientId(clientId).Data;
					BetterDataManager.AddToBanList(data.FriendCode, data.Puid);
				}
			}
		}
	}
}
