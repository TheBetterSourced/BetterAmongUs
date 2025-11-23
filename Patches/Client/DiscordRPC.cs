using System;
using System.Runtime.CompilerServices;
using AmongUs.Data;
using BetterAmongUs.Modules;
using Discord;
using HarmonyLib;

namespace BetterAmongUs.Patches.Client
{
	// Token: 0x02000034 RID: 52
	
	
	[HarmonyPatch(typeof(ActivityManager), "UpdateActivity")]
	internal static class DiscordRPC
	{
		// Token: 0x060000AA RID: 170 RVA: 0x00008890 File Offset: 0x00006A90
		private static void Prefix([HarmonyArgument(0)] Activity activity)
		{
			bool flag = activity == null;
			if (!flag)
			{
				string details = "BAU " + BAUPlugin.GetVersionText(false);
				activity.Details = details;
				bool flag2 = activity.State == "In Menus";
				if (!flag2)
				{
					try
					{
						bool flag3 = !DataManager.Settings.Gameplay.StreamerMode;
						if (flag3)
						{
							DiscordRPC.UpdateRegionAndLobbyCode();
							bool flag4 = !string.IsNullOrEmpty(DiscordRPC.lobbycode) && !string.IsNullOrEmpty(DiscordRPC.region);
							if (flag4)
							{
								bool isNormalGame = GameState.IsNormalGame;
								if (isNormalGame)
								{
									DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
									defaultInterpolatedStringHandler.AppendLiteral("BAU - ");
									defaultInterpolatedStringHandler.AppendFormatted(DiscordRPC.lobbycode);
									defaultInterpolatedStringHandler.AppendLiteral(" (");
									defaultInterpolatedStringHandler.AppendFormatted(DiscordRPC.region);
									defaultInterpolatedStringHandler.AppendLiteral(")");
									details = defaultInterpolatedStringHandler.ToStringAndClear();
								}
								else
								{
									bool isHideNSeek = GameState.IsHideNSeek;
									if (isHideNSeek)
									{
										DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(21, 2);
										defaultInterpolatedStringHandler2.AppendLiteral("BAU Hide & Seek - ");
										defaultInterpolatedStringHandler2.AppendFormatted(DiscordRPC.lobbycode);
										defaultInterpolatedStringHandler2.AppendLiteral(" (");
										defaultInterpolatedStringHandler2.AppendFormatted(DiscordRPC.region);
										defaultInterpolatedStringHandler2.AppendLiteral(")");
										details = defaultInterpolatedStringHandler2.ToStringAndClear();
									}
								}
							}
						}
						else
						{
							bool isHideNSeek2 = GameState.IsHideNSeek;
							if (isHideNSeek2)
							{
								details = "BAU v1.3.0 - Hide & Seek";
							}
						}
					}
					catch
					{
					}
					activity.Details = details;
				}
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00008A2C File Offset: 0x00006C2C
		private static void UpdateRegionAndLobbyCode()
		{
			bool isLobby = GameState.IsLobby;
			if (isLobby)
			{
				GameStartManager instance = DestroyableSingleton<GameStartManager>.Instance;
				bool flag = ((instance != null) ? instance.GameRoomNameCode : null) != null;
				if (flag)
				{
					DiscordRPC.lobbycode = DestroyableSingleton<GameStartManager>.Instance.GameRoomNameCode.text;
					DiscordRPC.region = DestroyableSingleton<ServerManager>.Instance.CurrentRegion.Name;
					string a = DiscordRPC.region;
					bool flag2 = !(a == "North America");
					string text;
					if (flag2)
					{
						bool flag3 = !(a == "Europe");
						if (flag3)
						{
							bool flag4 = !(a == "Asia");
							if (flag4)
							{
								bool flag5 = DiscordRPC.region.Contains("MNA");
								if (flag5)
								{
									text = "MNA";
								}
								else
								{
									bool flag6 = DiscordRPC.region.Contains("MEU");
									if (flag6)
									{
										text = "MEU";
									}
									else
									{
										bool flag7 = DiscordRPC.region.Contains("MAS");
										if (flag7)
										{
											text = "MAS";
										}
										else
										{
											text = DiscordRPC.region;
										}
									}
								}
							}
							else
							{
								text = "AS";
							}
						}
						else
						{
							text = "EU";
						}
					}
					else
					{
						text = "NA";
					}
					DiscordRPC.region = text;
				}
			}
		}

		// Token: 0x04000053 RID: 83
		private static string lobbycode = "";

		// Token: 0x04000054 RID: 84
		private static string region = "";
	}
}
