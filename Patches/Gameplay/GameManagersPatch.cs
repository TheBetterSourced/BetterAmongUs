using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Enums;
using BetterAmongUs.Managers;
using BetterAmongUs.Modules;
using BetterAmongUs.Mono;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace BetterAmongUs.Patches.Gameplay
{
	// Token: 0x02000012 RID: 18
	[HarmonyPatch]
	internal static class GameManagersPatch
	{
		// Token: 0x020000FA RID: 250
		[HarmonyPatch(typeof(GameManager))]
		internal static class GameManagerPatch
		{
			// Token: 0x060005BE RID: 1470 RVA: 0x00021016 File Offset: 0x0001F216
			[HarmonyPatch("EndGame")]
			[HarmonyPostfix]
			private static void EndGame_Postfix()
			{
				HostManager.SyncNames(NameSyncType.Reset);
			}
		}

		// Token: 0x020000FB RID: 251
		
		
		[HarmonyPatch(typeof(EndGameManager))]
		internal static class EndGameManagerPatch
		{
			// Token: 0x060005BF RID: 1471 RVA: 0x00021020 File Offset: 0x0001F220
			[HarmonyPatch("SetEverythingUp")]
			[HarmonyPostfix]
			private static void SetEverythingUp_Postfix(EndGameManager __instance)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 2);
				defaultInterpolatedStringHandler.AppendLiteral("Game Has Ended - ");
				defaultInterpolatedStringHandler.AppendFormatted(Enum.GetName(typeof(MapNames), GameState.GetActiveMapId));
				defaultInterpolatedStringHandler.AppendLiteral("/");
				defaultInterpolatedStringHandler.AppendFormatted<byte>(GameState.GetActiveMapId);
				Logger.LogHeader(defaultInterpolatedStringHandler.ToStringAndClear(), "GamePlayManager", false, true);
				Logger.LogHeader("Game Summary Start", "GameSummary", false, true);
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(__instance.WinText.gameObject, __instance.WinText.transform.parent.transform);
				gameObject.name = "SummaryObj (TMP)";
				gameObject.transform.SetSiblingIndex(0);
				bool instanceExists = DestroyableSingleton<HudManager>.InstanceExists;
				Camera camera;
				if (instanceExists)
				{
					camera = DestroyableSingleton<HudManager>.Instance.GetComponentInChildren<Camera>();
				}
				else
				{
					camera = Camera.main;
				}
				gameObject.transform.position = AspectPosition.ComputeWorldPosition(Camera.main, (AspectPosition.EdgeAlignments)9, new Vector3(1f, 0.2f, -5f));
				gameObject.transform.localScale = new Vector3(0.22f, 0.22f, 0.22f);
				TextMeshPro component = gameObject.GetComponent<TextMeshPro>();
				bool flag = component != null;
				if (flag)
				{
					component.autoSizeTextContainer = false;
					component.enableAutoSizing = false;
					component.lineSpacing = -25f;
					component.alignment = (TextAlignmentOptions)257;
					component.color = Color.white;
					NetworkedPlayerInfo[] array = (from pd in GameData.Instance.AllPlayers.ToArray()
					orderby pd.Disconnected, pd.IsDead, !pd.Role.IsImpostor
					select pd).ToArray<NetworkedPlayerInfo>();
					string text;
					string text2;
					string value;
					switch (EndGameResult.CachedGameOverReason)
					{
					case (GameOverReason)0:
						text = Translator.GetString("2297", null, false, true, false);
						text2 = Translator.GetString("Game.Summary.Result.ImpostersVotedOut", null, false, true, false);
						value = "#8cffff";
						break;
					case (GameOverReason)1:
						text = Translator.GetString("2297", null, false, true, false);
						text2 = Translator.GetString("Game.Summary.Result.TasksCompletion", null, false, true, false);
						value = "#8cffff";
						break;
					case (GameOverReason)2:
						text = Translator.GetString("3350", null, false, true, false);
						text2 = Translator.GetString("Game.Summary.Result.CrewOutnumbered", null, false, true, false);
						value = "#f00202";
						break;
					case (GameOverReason)3:
						text = Translator.GetString("3350", null, false, true, false);
						text2 = Translator.GetString("Game.Summary.Result.CrewOutnumbered", null, false, true, false);
						value = "#f00202";
						break;
					case (GameOverReason)4:
						text = Translator.GetString("3350", null, false, true, false);
						text2 = Translator.GetString("Game.Summary.Result.Sabotage", null, false, true, false);
						value = "#f00202";
						break;
					case (GameOverReason)5:
						text = Translator.GetString("2297", null, false, true, false);
						text2 = Translator.GetString("Game.Summary.Result.ImpostorsDisconnected", null, false, true, false);
						value = "#8cffff";
						break;
					case (GameOverReason)6:
						text = Translator.GetString("3350", null, false, true, false);
						text2 = Translator.GetString("Game.Summary.Result.CrematesDisconnected", null, false, true, false);
						value = "#f00202";
						break;
					case (GameOverReason)7:
						text = Translator.GetString("Game.Summary.Hiders", null, false, true, false);
						text2 = Translator.GetString("Game.Summary.Result.TimeOut", null, false, true, false);
						value = "#8cffff";
						break;
					case (GameOverReason)8:
						text = Translator.GetString("Game.Summary.Seekers", null, false, true, false);
						text2 = Translator.GetString("Game.Summary.Result.NoSurvivors", null, false, true, false);
						value = "#f00202";
						break;
					default:
						text = "Unknown";
						text2 = "Unknown";
						value = "#ffffff";
						break;
					}
					Logger.Log(text + ": " + text2, "GameSummary", true, System.ConsoleColor.White, false);
					string text3 = "<align=\"center\"><size=150%>   " + Translator.GetString("GameSummary", null, false, true, false) + "</size></align>";
					string str = text3;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 5);
					defaultInterpolatedStringHandler.AppendLiteral("\n\n<size=90%><color=");
					defaultInterpolatedStringHandler.AppendFormatted(value);
					defaultInterpolatedStringHandler.AppendLiteral(">");
					defaultInterpolatedStringHandler.AppendFormatted(text);
					defaultInterpolatedStringHandler.AppendLiteral(" ");
					defaultInterpolatedStringHandler.AppendFormatted(Translator.GetString("Game.Summary.Won", null, false, true, false));
					defaultInterpolatedStringHandler.AppendLiteral("</color></size>");
					defaultInterpolatedStringHandler.AppendLiteral("\n<size=60%>\n");
					defaultInterpolatedStringHandler.AppendFormatted(Translator.GetString("Game.Summary.By", null, false, true, false));
					defaultInterpolatedStringHandler.AppendLiteral(" ");
					defaultInterpolatedStringHandler.AppendFormatted(text2);
					defaultInterpolatedStringHandler.AppendLiteral("</size>");
					text3 = str + defaultInterpolatedStringHandler.ToStringAndClear();
					StringBuilder stringBuilder = new StringBuilder();
					NetworkedPlayerInfo[] array2 = array;
					for (int i = 0; i < array2.Length; i++)
					{
						GameManagersPatch.EndGameManagerPatch.Closure closure;
						closure.data = array2[i];
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
						defaultInterpolatedStringHandler.AppendLiteral("<color=");
						defaultInterpolatedStringHandler.AppendFormatted(Utils.Color32ToHex(Palette.PlayerColors[closure.data.DefaultOutfit.ColorId]));
						defaultInterpolatedStringHandler.AppendLiteral(">");
						defaultInterpolatedStringHandler.AppendFormatted(closure.data.BetterData().RealName);
						defaultInterpolatedStringHandler.AppendLiteral("</color>");
						string value2 = defaultInterpolatedStringHandler.ToStringAndClear();
						bool isImpostor = closure.data.Role.IsImpostor;
						string value3;
						if (isImpostor)
						{
							string str2 = "(";
							string str3 = GameManagersPatch.EndGameManagerPatch._playerTheme(closure.data.RoleType.GetRoleName(), ref closure);
							string str4 = ") → ";
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
							defaultInterpolatedStringHandler.AppendFormatted(Translator.GetString("Kills", null, false, true, false));
							defaultInterpolatedStringHandler.AppendLiteral(": ");
							defaultInterpolatedStringHandler.AppendFormatted<int>(closure.data.BetterData().RoleInfo.Kills);
							value3 = str2 + str3 + str4 + GameManagersPatch.EndGameManagerPatch._playerTheme(defaultInterpolatedStringHandler.ToStringAndClear(), ref closure);
						}
						else
						{
							string str5 = "(";
							string str6 = GameManagersPatch.EndGameManagerPatch._playerTheme(closure.data.RoleType.GetRoleName(), ref closure);
							string str7 = ") → ";
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
							defaultInterpolatedStringHandler.AppendFormatted(Translator.GetString("Tasks", null, false, true, false));
							defaultInterpolatedStringHandler.AppendLiteral(": ");
							defaultInterpolatedStringHandler.AppendFormatted<int>(closure.data.Tasks.WhereIl2Cpp((NetworkedPlayerInfo.TaskInfo task) => task.Complete).Count);
							defaultInterpolatedStringHandler.AppendLiteral("/");
							defaultInterpolatedStringHandler.AppendFormatted<int>(closure.data.Tasks.Count);
							value3 = str5 + str6 + str7 + GameManagersPatch.EndGameManagerPatch._playerTheme(defaultInterpolatedStringHandler.ToStringAndClear(), ref closure);
						}
						bool disconnected = closure.data.Disconnected;
						string value4;
						if (disconnected)
						{
							value4 = "『<color=#838383><b>" + Translator.GetString("DC", null, false, true, false) + "</b></color>』";
						}
						else
						{
							bool flag2 = !closure.data.IsDead;
							if (flag2)
							{
								value4 = "『<color=#80ff00><b>" + Translator.GetString("Alive", null, false, true, false) + "</b></color>』";
							}
							else
							{
								bool isDead = closure.data.IsDead;
								if (isDead)
								{
									value4 = "『<color=#ff0600><b>" + Translator.GetString("Dead", null, false, true, false) + "</b></color>』";
								}
								else
								{
									value4 = "『<color=#838383<b>Unknown</b></color>』";
								}
							}
						}
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
						defaultInterpolatedStringHandler.AppendFormatted(value2);
						defaultInterpolatedStringHandler.AppendLiteral(" ");
						defaultInterpolatedStringHandler.AppendFormatted(value3);
						defaultInterpolatedStringHandler.AppendLiteral(" ");
						defaultInterpolatedStringHandler.AppendFormatted(value4);
						Logger.Log(defaultInterpolatedStringHandler.ToStringAndClear(), "GameSummary", true, System.ConsoleColor.White, false);
						StringBuilder stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder3 = stringBuilder2;
						StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(5, 3, stringBuilder2);
						appendInterpolatedStringHandler.AppendLiteral("- ");
						appendInterpolatedStringHandler.AppendFormatted(value2);
						appendInterpolatedStringHandler.AppendLiteral(" ");
						appendInterpolatedStringHandler.AppendFormatted(value3);
						appendInterpolatedStringHandler.AppendLiteral(" ");
						appendInterpolatedStringHandler.AppendFormatted(value4);
						appendInterpolatedStringHandler.AppendLiteral("\n");
						stringBuilder3.AppendLine(ref appendInterpolatedStringHandler);
					}
					TMP_Text tmp_Text = component;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 2);
					defaultInterpolatedStringHandler.AppendFormatted(text3);
					defaultInterpolatedStringHandler.AppendLiteral("\n\n<size=58%>");
					defaultInterpolatedStringHandler.AppendFormatted<StringBuilder>(stringBuilder);
					defaultInterpolatedStringHandler.AppendLiteral("</size>");
					tmp_Text.text = defaultInterpolatedStringHandler.ToStringAndClear();
					Logger.LogHeader("Game Summary End", "GameSummary", false, true);
				}
			}

			// Token: 0x060005C0 RID: 1472 RVA: 0x000218F4 File Offset: 0x0001FAF4
			[HarmonyPatch("ShowButtons")]
			[HarmonyPrefix]
			private static bool ShowButtons_Prefix(EndGameManager __instance)
			{
				__instance.FrontMost.gameObject.SetActive(false);
				__instance.Navigation.ShowDefaultNavigation();
				bool flag = !GameState.IsLocalGame;
				if (flag)
				{
					__instance.Navigation.ShowNavigationToProgressionScreen();
					__instance.Navigation.ContinueButton.transform.Find("ContinueButton").position -= new Vector3(0.5f, 0.2f, 0f);
				}
				return false;
			}

			// Token: 0x060005C1 RID: 1473 RVA: 0x00021980 File Offset: 0x0001FB80
			[CompilerGenerated]
			internal static string _playerTheme(string text, ref GameManagersPatch.EndGameManagerPatch.Closure A_1)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
				defaultInterpolatedStringHandler.AppendLiteral("<color=");
				defaultInterpolatedStringHandler.AppendFormatted(Utils.GetTeamHexColor(A_1.data.Role.TeamType));
				defaultInterpolatedStringHandler.AppendLiteral(">");
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral("</color>");
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}

			// Token: 0x02000184 RID: 388
			
			internal struct Closure
			{
				// Token: 0x040002DC RID: 732
				
				public NetworkedPlayerInfo data;
			}
		}
	}
}
