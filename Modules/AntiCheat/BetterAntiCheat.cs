using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using BetterAmongUs.Data;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Items.Structs;
using BetterAmongUs.Managers;
using BetterAmongUs.Mono;
using BetterAmongUs.Network;
using BetterAmongUs.Patches.Gameplay.UI.Settings;
using HarmonyLib;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000061 RID: 97
	
	
	internal class BetterAntiCheat
	{
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000224 RID: 548 RVA: 0x00010FD4 File Offset: 0x0000F1D4
		internal static bool IsEnabled
		{
			get
			{
				PlayerControl localPlayer = PlayerControl.LocalPlayer;
				bool flag = localPlayer == null;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					NetworkedPlayerInfo data = localPlayer.Data;
					bool? flag2 = (data != null) ? new bool?(data.IsIncomplete) : null;
					bool flag3 = false;
					result = (flag2.GetValueOrDefault() == flag3 & flag2 != null);
				}
				return result;
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00011040 File Offset: 0x0000F240
		internal static void Update()
		{
			bool flag = GameState.IsHost && GameState.IsInGame;
			if (flag)
			{
				using (List<PlayerControl>.Enumerator enumerator = BAUPlugin.AllPlayerControls.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						PlayerControl player = enumerator.Current;
						bool flag2 = BetterGameSettings.InvalidFriendCode.GetBool() && BetterAntiCheat.IsInvalidFriendCode(player.Data.FriendCode);
						if (flag2)
						{
							string @string = Translator.GetString("AntiCheat.Reason.InvalidFriendCode", null, false, true, false);
							string setReasonInfo = string.Format(Translator.GetString("AntiCheat.KickMessage", null, false, true, false), Translator.GetString("AntiCheat.ByAntiCheat", null, false, true, false), @string);
							player.Kick(true, setReasonInfo, true, false, false);
						}
						else
						{
							bool flag3 = BetterDataManager.BetterDataFile.SickoData.Any((UserInfo info) => info.CheckPlayerData(player.Data));
							if (flag3)
							{
								string string2 = Translator.GetString("AntiCheat.Reason.SickoMenuUser", null, false, true, false);
								string setReasonInfo2 = string.Format(Translator.GetString("AntiCheat.KickMessage", null, false, true, false), Translator.GetString("AntiCheat.ByAntiCheat", null, false, true, false), string2);
								player.Kick(true, setReasonInfo2, true, false, false);
							}
							else
							{
								bool flag4 = BetterDataManager.BetterDataFile.AUMData.Any((UserInfo info) => info.CheckPlayerData(player.Data));
								if (flag4)
								{
									string string3 = Translator.GetString("AntiCheat.Reason.AUMUser", null, false, true, false);
									string setReasonInfo3 = string.Format(Translator.GetString("AntiCheat.KickMessage", null, false, true, false), Translator.GetString("AntiCheat.ByAntiCheat", null, false, true, false), string3);
									player.Kick(true, setReasonInfo3, true, false, false);
								}
								else
								{
									bool flag5 = BetterDataManager.BetterDataFile.KNData.Any((UserInfo info) => info.CheckPlayerData(player.Data));
									if (flag5)
									{
										string string4 = Translator.GetString("AntiCheat.Reason.KNUser", null, false, true, false);
										string setReasonInfo4 = string.Format(Translator.GetString("AntiCheat.KickMessage", null, false, true, false), Translator.GetString("AntiCheat.ByAntiCheat", null, false, true, false), string4);
										player.Kick(true, setReasonInfo4, true, false, false);
									}
									else
									{
										bool flag6 = BetterDataManager.BetterDataFile.CheatData.Any((UserInfo info) => info.CheckPlayerData(player.Data));
										if (flag6)
										{
											string string5 = Translator.GetString("AntiCheat.Reason.KnownCheater", null, false, true, false);
											string setReasonInfo5 = string.Format(Translator.GetString("AntiCheat.KickMessage", null, false, true, false), Translator.GetString("AntiCheat.ByAntiCheat", null, false, true, false), string5);
											player.Kick(true, setReasonInfo5, true, false, false);
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000226 RID: 550 RVA: 0x000112F4 File Offset: 0x0000F4F4
		internal static bool IsInvalidFriendCode(string friendCode)
		{
			bool flag = string.IsNullOrEmpty(friendCode);
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				Regex regex = new Regex("^[a-zA-Z0-9#]+$", RegexOptions.Compiled);
				Regex regex2 = new Regex("^#[0-9]{4}$", RegexOptions.Compiled);
				bool flag2 = regex.IsMatch(friendCode) && regex2.IsMatch(friendCode) && !friendCode.Contains(' ');
				bool flag3 = flag2;
				if (flag3)
				{
					int length = Regex.Replace(friendCode, "^#[0-9]{4}$", string.Empty).Length;
					bool flag4 = length > 10 || length < 5;
					flag2 = !flag4;
				}
				result = !flag2;
			}
			return result;
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0001138C File Offset: 0x0000F58C
		internal static void HandleCheatRPCBeforeCheck(PlayerControl player, byte callId, MessageReader oldReader)
		{
			MessageReader reader = MessageReader.Get(oldReader);
			bool flag = !BetterAntiCheat.IsEnabled;
			if (!flag)
			{
				RPCHandler.HandleRPC(callId, player, reader, HandlerFlag.CheatRpcCheck);
			}
		}

		// Token: 0x06000228 RID: 552 RVA: 0x000113BC File Offset: 0x0000F5BC
		internal static void CheckRPC(PlayerControl player, byte callId, MessageReader oldReader)
		{
			MessageReader messageReader = MessageReader.Get(oldReader);
			bool flag = player == null || ((player != null) ? player.Data : null) == null || messageReader == null;
			if (!flag)
			{
				bool flag2 = !BetterAntiCheat.IsEnabled || !BAUPlugin.AntiCheat.Value || (GameState.IsBetterHostLobby && !GameState.IsHost) || !BetterGameSettings.DetectInvalidRPCs.GetBool();
				if (!flag2)
				{
					bool flag3 = player.IsLocalPlayer() && player.IsHost();
					if (!flag3)
					{
						RPCHandler.HandleRPC(callId, player, messageReader, HandlerFlag.AntiCheat);
					}
				}
			}
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0001145C File Offset: 0x0000F65C
		internal static bool CheckCancelRPC(PlayerControl player, byte callId, MessageReader oldReader)
		{
			bool result;
			try
			{
				MessageReader messageReader = MessageReader.Get(oldReader);
				bool flag = player == null || ((player != null) ? player.Data : null) == null || messageReader == null;
				if (flag)
				{
					result = true;
				}
				else
				{
					// ALWAYS check for known cheat menu RPCs FIRST (even from host, before ANY other checks)
					// This check bypasses all anti-cheat settings and always runs
					bool isKnownCheatRPC = BetterAntiCheat.IsKnownCheatMenuRPC((int)callId);
					if (isKnownCheatRPC)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 2);
						defaultInterpolatedStringHandler.AppendLiteral("Cheat menu detected! Known cheat RPC ");
						defaultInterpolatedStringHandler.AppendFormatted<byte>(callId);
						defaultInterpolatedStringHandler.AppendLiteral(" from ");
						defaultInterpolatedStringHandler.AppendFormatted((player.BetterData() != null) ? player.BetterData().RealName : player.Data.PlayerName);
						Logger.LogCheat(defaultInterpolatedStringHandler.ToStringAndClear(), "AntiCheat", false, true);
						BetterNotificationManager.NotifyCheat(player, defaultInterpolatedStringHandler.ToStringAndClear(), Translator.GetString("AntiCheat.HasBeenDetectedWithCheat2", null, false, true, false), true, false);
						result = false;
					}
					else
					{
						bool flag2 = !BetterAntiCheat.IsEnabled || !BAUPlugin.AntiCheat.Value || (GameState.IsBetterHostLobby && !GameState.IsHost) || !BetterGameSettings.DetectInvalidRPCs.GetBool();
						if (flag2)
						{
							result = true;
						}
						else
						{
							bool flag3 = player.IsLocalPlayer() && player.IsHost();
							if (flag3)
							{
								result = true;
							}
							else
							{
								// Check for unregistered RPCs (now also checks host)
								bool flag4 = !BetterAntiCheat.TrustedRPCs((int)callId);
								if (flag4)
								{
									DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 2);
									defaultInterpolatedStringHandler.AppendLiteral("Cheat client detected! Unregistered RPC ");
									defaultInterpolatedStringHandler.AppendFormatted<byte>(callId);
									defaultInterpolatedStringHandler.AppendLiteral(" from ");
									defaultInterpolatedStringHandler.AppendFormatted((player.BetterData() != null) ? player.BetterData().RealName : player.Data.PlayerName);
									BetterNotificationManager.NotifyCheat(player, defaultInterpolatedStringHandler.ToStringAndClear(), Translator.GetString("AntiCheat.HasBeenDetectedWithCheat2", null, false, true, false), true, false);
									result = false;
								}
								else
								{
									bool flag5 = !RPCHandler.HandleRPC(callId, player, messageReader, HandlerFlag.AntiCheatCancel);
									if (flag5)
									{
										result = false;
									}
									else
									{
										bool flag6 = !player.IsHost();
										if (flag6)
										{
											bool flag7 = callId == 22 || callId == 29 || callId == 61;
											bool flag8 = flag7;
											if (flag8)
											{
											bool flag9 = BetterNotificationManager.NotifyCheat(player, string.Format(Translator.GetString("AntiCheat.InvalidHostRPC", null, false, true, false), Enum.GetName<RpcCalls>((RpcCalls)callId)), "", true, false);
											if (flag9)
											{
												DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 3);
												defaultInterpolatedStringHandler2.AppendFormatted(player.BetterData().RealName);
												defaultInterpolatedStringHandler2.AppendLiteral(" ");
												defaultInterpolatedStringHandler2.AppendFormatted(Enum.GetName<RpcCalls>((RpcCalls)callId));
												defaultInterpolatedStringHandler2.AppendLiteral(": ");
												defaultInterpolatedStringHandler2.AppendFormatted<bool>(!player.IsHost());
												Logger.LogCheat(defaultInterpolatedStringHandler2.ToStringAndClear(), "AntiCheat", false, true);
											}
											return false;
										}
									}
									bool isInGamePlay = GameState.IsInGamePlay;
									if (isInGamePlay)
									{
										bool flag10 = callId - 8 <= 2 || callId == 17 || callId - 36 <= 1;
										bool flag11 = flag10;
										if (flag11)
										{
											bool flag12 = BetterNotificationManager.NotifyCheat(player, string.Format(Translator.GetString("AntiCheat.InvalidSetRPC", null, false, true, false), Enum.GetName<RpcCalls>((RpcCalls)callId)), "", true, false);
											if (flag12)
											{
												DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(3, 3);
												defaultInterpolatedStringHandler3.AppendFormatted(player.BetterData().RealName);
												defaultInterpolatedStringHandler3.AppendLiteral(" ");
												defaultInterpolatedStringHandler3.AppendFormatted(Enum.GetName<RpcCalls>((RpcCalls)callId));
												defaultInterpolatedStringHandler3.AppendLiteral(": ");
												defaultInterpolatedStringHandler3.AppendFormatted<bool>(GameState.IsInGamePlay);
												Logger.LogCheat(defaultInterpolatedStringHandler3.ToStringAndClear(), "AntiCheat", false, true);
											}
											return false;
										}
									}
									bool flag13 = GameState.IsInGame && GameState.IsLobby;
									if (flag13)
									{
										bool flag14 = callId <= 4;
										if (flag14)
										{
											bool flag15 = callId != 1 && callId != 4;
											if (flag15)
											{
												goto IL_435;
											}
										}
										else
										{
											switch (callId)
											{
											case 11:
											case 12:
											case 14:
											case 16:
											case 19:
											case 20:
											case 22:
											case 24:
											case 25:
											case 27:
											case 31:
											case 32:
											case 34:
												break;
											case 13:
											case 15:
											case 17:
											case 18:
											case 21:
											case 23:
											case 26:
											case 28:
											case 29:
											case 30:
											case 33:
												goto IL_435;
											default:
												switch (callId)
												{
												case 44:
												case 45:
												case 46:
												case 47:
												case 48:
												case 52:
												case 55:
												case 56:
												case 62:
												case 63:
												case 64:
												case 65:
													break;
												case 49:
												case 50:
												case 51:
												case 53:
												case 54:
												case 57:
												case 58:
												case 59:
												case 60:
												case 61:
													goto IL_435;
												default:
													goto IL_435;
												}
												break;
											}
										}
										bool flag16 = true;
										goto IL_439;
										IL_435:
										flag16 = false;
										IL_439:
										bool flag17 = flag16;
										if (flag17)
										{
											bool flag18 = BetterNotificationManager.NotifyCheat(player, string.Format(Translator.GetString("AntiCheat.InvalidLobbyRPC", null, false, true, false), Enum.GetName<RpcCalls>((RpcCalls)callId)), "", true, false);
											if (flag18)
											{
												DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(7, 4);
												defaultInterpolatedStringHandler4.AppendFormatted(player.BetterData().RealName);
												defaultInterpolatedStringHandler4.AppendLiteral(" ");
												defaultInterpolatedStringHandler4.AppendFormatted(Enum.GetName<RpcCalls>((RpcCalls)callId));
												defaultInterpolatedStringHandler4.AppendLiteral(": ");
												defaultInterpolatedStringHandler4.AppendFormatted<bool>(GameState.IsInGame);
												defaultInterpolatedStringHandler4.AppendLiteral(" && ");
												defaultInterpolatedStringHandler4.AppendFormatted<bool>(GameState.IsLobby);
												Logger.LogCheat(defaultInterpolatedStringHandler4.ToStringAndClear(), "AntiCheat", false, true);
											}
											return false;
										}
									}
									result = true;
								}
							}
						}
					}
				}
			}
			}
			catch (System.Exception ex)
			{
				Logger.Error(ex, "Error", false, true);
				result = true;
			}
			return result;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x000119A8 File Offset: 0x0000FBA8
		internal static void HandleRPC(PlayerControl player, byte callId, MessageReader oldReader)
		{
			bool flag = player == null || ((player != null) ? player.Data : null) == null || player.IsLocalPlayer();
			if (!flag)
			{
				MessageReader reader = MessageReader.Get(oldReader);
				RPCHandler.HandleRPC(callId, player, reader, HandlerFlag.Handle);
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x000119FC File Offset: 0x0000FBFC
		internal static bool RpcUpdateSystemCheck(PlayerControl player, SystemTypes systemType, MessageReader oldReader)
		{
			bool flag = (Utils.SystemTypeIsSabotage(systemType) || systemType == (SystemTypes)16) && GameState.IsPrivateOnlyLobby && BetterGameSettings.DisableSabotages.GetBool();
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				MessageReader messageReader = MessageReader.Get(oldReader);
				StaticInstanceAttribute<RPCHandler>.GetClassInstance<UpdateSystemHandler>().CatchedSystemType = systemType;
				bool flag2 = RPCHandler.HandleRPC(35, player, messageReader, HandlerFlag.AntiCheatCancel);
				bool flag3 = !flag2;
				if (flag3)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 2);
					defaultInterpolatedStringHandler.AppendLiteral("RPC canceled by Anti-Cheat: ");
					defaultInterpolatedStringHandler.AppendFormatted(Enum.GetName(typeof(SystemTypes), systemType));
					defaultInterpolatedStringHandler.AppendLiteral(" - ");
					defaultInterpolatedStringHandler.AppendFormatted<byte>(MessageReader.Get(messageReader).ReadByte());
					Logger.LogCheat(defaultInterpolatedStringHandler.ToStringAndClear(), "AntiCheat", false, true);
				}
				result = flag2;
			}
			return result;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00011AD0 File Offset: 0x0000FCD0
		internal static bool TrustedRPCs(int RPCId)
		{
			foreach (object obj in Enum.GetValues(typeof(RpcCalls)))
			{
				RpcCalls rpcCalls = (RpcCalls)obj;
				bool flag = rpcCalls == (RpcCalls)RPCId;
				if (flag)
				{
					return true;
				}
			}
			foreach (object obj2 in Enum.GetValues(typeof(CustomRPC)))
			{
				CustomRPC customRPC = (CustomRPC)obj2;
				bool flag2 = (int)((byte)customRPC) == RPCId || (int)((byte)customRPC) == RPCId || (int)((byte)((short)customRPC)) == RPCId;
				if (flag2)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00011B00 File Offset: 0x0000FD00
		internal static bool IsKnownCheatMenuRPC(int RPCId)
		{
			// Known cheat menu RPCs (Sickomenu, etc.)
			// RPC 167 is a known cheat menu RPC
			return RPCId == 167 || RPCId == 168 || RPCId == 169 || RPCId == 170;
		}

		// Token: 0x0200014B RID: 331
		
		[HarmonyPatch(typeof(PlatformSpecificData))]
		private class PlatformSpecificDataPatch
		{
			// Token: 0x060006C4 RID: 1732 RVA: 0x00024C90 File Offset: 0x00022E90
			
			[HarmonyPatch("Deserialize")]
			[HarmonyPostfix]
			internal static void Deserialize_Postfix(PlatformSpecificData __instance)
			{
				bool flag = !BAUPlugin.AntiCheat.Value || !GameState.IsVanillaServer;
				if (!flag)
				{
					bool isLobby = GameState.IsLobby;
					if (isLobby)
					{
						try
						{
							new LateTask(delegate()
							{
								IEnumerable<PlayerControl> allPlayerControls = BAUPlugin.AllPlayerControls;
								Func<PlayerControl, bool> predicate = (PlayerControl pc) => pc.GetClient().PlatformData == __instance;
								PlayerControl playerControl = allPlayerControls.FirstOrDefault(predicate);
								bool flag2 = playerControl != null;
								if (flag2)
								{
									PlatformSpecificData _instance = __instance;
									bool flag3 = _instance == null;
									bool flag4;
									if (flag3)
									{
										flag4 = false;
									}
									else
									{
										Platforms platform = _instance.Platform;
										flag4 = true;
									}
									bool flag5 = flag4;
									if (flag5)
									{
										Platforms platform2 = __instance.Platform;
										bool flag6 = platform2 == (Platforms)4 || platform2 == (Platforms)9;
										bool flag7 = flag6;
										if (flag7)
										{
											int length = __instance.XboxPlatformId.ToString().Length;
											flag6 = (length < 10 || length > 16);
											bool flag8 = flag6;
											if (flag8)
											{
												playerControl.ReportPlayer((InnerNet.ReportReasons)2);
												BetterNotificationManager.NotifyCheat(playerControl, Translator.GetString("AntiCheat.Reason.PlatformSpoofer", null, false, true, false), Translator.GetString("AntiCheat.HasBeenDetectedWithCheat", null, false, true, false), true, false);
												DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
												defaultInterpolatedStringHandler.AppendFormatted(playerControl.BetterData().RealName);
												defaultInterpolatedStringHandler.AppendLiteral(" ");
												defaultInterpolatedStringHandler.AppendFormatted(Translator.GetString("AntiCheat.PlatformSpoofer", null, false, true, false));
												defaultInterpolatedStringHandler.AppendLiteral(": ");
												defaultInterpolatedStringHandler.AppendFormatted<ulong>(__instance.XboxPlatformId);
												Logger.LogCheat(defaultInterpolatedStringHandler.ToStringAndClear(), "AntiCheat", false, true);
											}
										}
										bool flag9 = __instance.Platform == (Platforms)10;
										if (flag9)
										{
											int length2 = __instance.PsnPlatformId.ToString().Length;
											flag6 = (length2 < 14 || length2 > 20);
											bool flag10 = flag6;
											if (flag10)
											{
												playerControl.ReportPlayer((InnerNet.ReportReasons)2);
												BetterNotificationManager.NotifyCheat(playerControl, Translator.GetString("AntiCheat.Reason.PlatformSpoofer", null, false, true, false), Translator.GetString("AntiCheat.HasBeenDetectedWithCheat", null, false, true, false), true, false);
												DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 3);
												defaultInterpolatedStringHandler2.AppendFormatted(playerControl.BetterData().RealName);
												defaultInterpolatedStringHandler2.AppendLiteral(" ");
												defaultInterpolatedStringHandler2.AppendFormatted(Translator.GetString("AntiCheat.PlatformSpoofer", null, false, true, false));
												defaultInterpolatedStringHandler2.AppendLiteral(": ");
												defaultInterpolatedStringHandler2.AppendFormatted<ulong>(__instance.PsnPlatformId);
												Logger.LogCheat(defaultInterpolatedStringHandler2.ToStringAndClear(), "AntiCheat", false, true);
											}
										}
										Platforms platform3 = __instance.Platform;
										bool flag11 = !Enum.IsDefined<Platforms>(__instance.Platform);
										if (flag11)
										{
											BetterNotificationManager.NotifyCheat(playerControl, Translator.GetString("AntiCheat.Reason.PlatformSpoofer", null, false, true, false), Translator.GetString("AntiCheat.HasBeenDetectedWithCheat", null, false, true, false), true, false);
										}
									}
								}
							}, 3.5f, "No Name Task", false);
						}
						catch
						{
						}
					}
				}
			}
		}
	}
}
