using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.OptionItems;
using BetterAmongUs.Modules;
using HarmonyLib;
using UnityEngine;

namespace BetterAmongUs.Patches.Gameplay
{
	// Token: 0x02000013 RID: 19
	[HarmonyPatch]
	internal static class LobbyPatch
	{
		// Token: 0x020000FC RID: 252
		[HarmonyPatch(typeof(LobbyBehaviour))]
		internal static class LobbyBehaviourPatch
		{
			// Token: 0x060005C2 RID: 1474 RVA: 0x000219F0 File Offset: 0x0001FBF0
			[HarmonyPatch("Start")]
			[HarmonyPostfix]
			private static void Start_Postfix()
			{
				OptionPlayerItem.ResetAllValues();
			}

			// Token: 0x060005C3 RID: 1475 RVA: 0x000219FC File Offset: 0x0001FBFC
			[HarmonyPatch("Update")]
			[HarmonyPostfix]
			private static void Update_Postfix()
			{
				bool value = BAUPlugin.DisableLobbyTheme.Value;
				if (value)
				{
					SoundManager.instance.StopSound(LobbyBehaviour.Instance.MapTheme);
				}
			}

			// Token: 0x060005C4 RID: 1476 RVA: 0x00021A2F File Offset: 0x0001FC2F
			[HarmonyPatch("RpcExtendLobbyTimer")]
			[HarmonyPostfix]
			private static void RpcExtendLobbyTimer_Postfix()
			{
				LobbyPatch.GameStartManagerPatch.lobbyTimer += 30f;
			}
		}

		// Token: 0x020000FD RID: 253
		[HarmonyPatch(typeof(LobbyViewSettingsPane))]
		internal static class LobbyViewSettingsPanePatch
		{
			// Token: 0x060005C5 RID: 1477 RVA: 0x00021A44 File Offset: 0x0001FC44
			
			[HarmonyPatch("Awake")]
			[HarmonyPostfix]
			private static void Awake_Postfix(LobbyViewSettingsPane __instance)
			{
				__instance.backButton.gameObject.SetUIColors(new string[]
				{
					"Icon"
				});
				__instance.taskTabButton.gameObject.SetUIColors(new string[]
				{
					"Icon"
				});
				__instance.rolesTabButton.gameObject.SetUIColors(new string[]
				{
					"Icon"
				});
			}
		}

		// Token: 0x020000FE RID: 254
		
		
		[HarmonyPatch(typeof(GameStartManager))]
		internal static class GameStartManagerPatch
		{
			// Token: 0x060005C6 RID: 1478 RVA: 0x00021AB0 File Offset: 0x0001FCB0
			[HarmonyPatch("Start")]
			[HarmonyPostfix]
			private static void Start_Postfix(GameStartManager __instance)
			{
				LobbyPatch.GameStartManagerPatch.lobbyTimer = 600f;
				PassiveButton startButton = __instance.StartButton;
				bool flag = startButton != null;
				if (flag)
				{
					GameObject gameObject = startButton.gameObject;
					bool flag2 = gameObject != null;
					if (flag2)
					{
						gameObject.SetUIColors(new string[]
						{
							"Icon"
						});
					}
				}
				PassiveButton editButton = __instance.EditButton;
				bool flag3 = editButton != null;
				if (flag3)
				{
					GameObject gameObject2 = editButton.gameObject;
					bool flag4 = gameObject2 != null;
					if (flag4)
					{
						gameObject2.SetUIColors(new string[]
						{
							"Icon"
						});
					}
				}
				PassiveButton clientViewButton = __instance.ClientViewButton;
				bool flag5 = clientViewButton != null;
				if (flag5)
				{
					GameObject gameObject3 = clientViewButton.gameObject;
					bool flag6 = gameObject3 != null;
					if (flag6)
					{
						gameObject3.SetUIColors(new string[]
						{
							"Icon"
						});
					}
				}
				PassiveButton hostViewButton = __instance.HostViewButton;
				bool flag7 = hostViewButton != null;
				if (flag7)
				{
					GameObject gameObject4 = hostViewButton.gameObject;
					bool flag8 = gameObject4 != null;
					if (flag8)
					{
						gameObject4.SetUIColors(new string[]
						{
							"Icon"
						});
					}
				}
				PassiveButton startButton2 = __instance.StartButton;
				bool flag9 = startButton2 != null;
				if (flag9)
				{
					Transform transform = startButton2.transform;
					bool flag10 = transform != null;
					if (flag10)
					{
						HostInfoPanel hostInfoPanel = __instance.HostInfoPanel;
						transform.SetParent((hostInfoPanel != null) ? hostInfoPanel.transform : null);
					}
				}
				SpriteRenderer startButtonClient = __instance.StartButtonClient;
				bool flag11 = startButtonClient == null;
				if (!flag11)
				{
					Transform transform2 = startButtonClient.transform;
					bool flag12 = transform2 == null;
					if (!flag12)
					{
						HostInfoPanel hostInfoPanel2 = __instance.HostInfoPanel;
						transform2.SetParent((hostInfoPanel2 != null) ? hostInfoPanel2.transform : null);
					}
				}
			}

			// Token: 0x060005C7 RID: 1479 RVA: 0x00021C84 File Offset: 0x0001FE84
			[HarmonyPatch("Update")]
			[HarmonyPrefix]
			private static void Update_Prefix(GameStartManager __instance)
			{
				LobbyPatch.GameStartManagerPatch.lobbyTimer = Mathf.Max(0f, LobbyPatch.GameStartManagerPatch.lobbyTimer -= Time.deltaTime);
				int value = (int)LobbyPatch.GameStartManagerPatch.lobbyTimer / 60;
				int value2 = (int)LobbyPatch.GameStartManagerPatch.lobbyTimer % 60;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted<int>(value, "00");
				defaultInterpolatedStringHandler.AppendLiteral(":");
				defaultInterpolatedStringHandler.AppendFormatted<int>(value2, "00");
				LobbyPatch.GameStartManagerPatch.lobbyTimerDisplay = defaultInterpolatedStringHandler.ToStringAndClear();
				__instance.MinPlayers = 1;
			}

			// Token: 0x060005C8 RID: 1480 RVA: 0x00021D0C File Offset: 0x0001FF0C
			[HarmonyPatch("Update")]
			[HarmonyPostfix]
			private static void Update_Postfix(GameStartManager __instance)
			{
				bool flag = !GameState.IsHost;
				if (flag)
				{
					__instance.StartButton.gameObject.SetActive(false);
				}
				else
				{
					__instance.GameStartTextParent.SetActive(false);
					__instance.StartButton.gameObject.SetActive(true);
					bool flag2 = __instance.startState == (GameStartManager.StartingStates)1;
					if (flag2)
					{
						__instance.StartButton.buttonText.text = string.Format("{0}: {1}", Translator.GetString((StringNames)149), (int)__instance.countDownTimer + 1);
					}
					else
					{
						__instance.StartButton.buttonText.text = Translator.GetString((StringNames)2171);
					}
				}
			}

			// Token: 0x060005C9 RID: 1481 RVA: 0x00021DB8 File Offset: 0x0001FFB8
			[HarmonyPatch("BeginGame")]
			[HarmonyPrefix]
			private static bool BeginGame_Prefix(GameStartManager __instance)
			{
				bool flag = __instance.startState == (GameStartManager.StartingStates)1;
				bool result;
				if (flag)
				{
					SoundManager.instance.StopSound(__instance.gameStartSound);
					__instance.ResetStartState();
					result = false;
				}
				else
				{
					bool key = Input.GetKey((KeyCode)304);
					if (key)
					{
						__instance.startState = (GameStartManager.StartingStates)1;
						__instance.FinallyBegin();
						result = false;
					}
					else
					{
						result = true;
					}
				}
				return result;
			}

			// Token: 0x060005CA RID: 1482 RVA: 0x00021E18 File Offset: 0x00020018
			[HarmonyPatch("FinallyBegin")]
			[HarmonyPrefix]
			private static void FinallyBegin_Prefix()
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 2);
				defaultInterpolatedStringHandler.AppendLiteral("Game Has Started - ");
				defaultInterpolatedStringHandler.AppendFormatted(Enum.GetName(typeof(MapNames), GameState.GetActiveMapId));
				defaultInterpolatedStringHandler.AppendLiteral("/");
				defaultInterpolatedStringHandler.AppendFormatted<byte>(GameState.GetActiveMapId);
				Logger.LogHeader(defaultInterpolatedStringHandler.ToStringAndClear(), "GamePlayManager", false, true);
			}

			// Token: 0x040001BE RID: 446
			internal static float lobbyTimer = 600f;

			// Token: 0x040001BF RID: 447
			internal static string lobbyTimerDisplay = "";
		}
	}
}
