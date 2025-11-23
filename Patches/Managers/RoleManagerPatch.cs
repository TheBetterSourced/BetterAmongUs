using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AmongUs.GameOptions;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.OptionItems;
using BetterAmongUs.Modules;
using BetterAmongUs.Mono;
using BetterAmongUs.Patches.Gameplay.UI.Settings;
using HarmonyLib;
using Hazel;
using InnerNet;
using UnityEngine;

namespace BetterAmongUs.Patches.Managers
{
	// Token: 0x02000011 RID: 17
	
	
	[HarmonyPatch(typeof(RoleManager))]
	internal static class RoleManagerPatch
	{
		// Token: 0x0600005B RID: 91 RVA: 0x00004990 File Offset: 0x00002B90
		[HarmonyPatch("SetRole")]
		[HarmonyPrefix]
		private static void RoleManager_Prefix(RoleManager __instance, PlayerControl targetPlayer, RoleTypes roleType)
		{
			bool flag = RoleManager.IsGhostRole(roleType) && !RoleManager.IsGhostRole(targetPlayer.Data.RoleType);
			if (flag)
			{
				targetPlayer.BetterData().RoleInfo.DeadDisplayRole = targetPlayer.Data.RoleType;
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000049E0 File Offset: 0x00002BE0
		[HarmonyPatch("SelectRoles")]
		[HarmonyPrefix]
		private static bool SelectRoles_Prefix()
		{
			bool flag = !GameState.IsHideNSeek;
			if (flag)
			{
				RoleManagerPatch.RegularBetterRoleAssignment();
			}
			else
			{
				RoleManagerPatch.HideAndSeekBetterRoleAssignment();
			}
			return false;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00004A14 File Offset: 0x00002C14
		internal static void RegularBetterRoleAssignment()
		{
			Logger.LogHeader("Better Role Assignment Has Started", "RoleManager", false, true);
			foreach (PlayerControl player2 in from pc in BAUPlugin.AllPlayerControls
			where !RoleManagerPatch.ImpostorMultiplier.ContainsKey(Utils.GetHashPuid(pc))
			select pc)
			{
				RoleManagerPatch.ImpostorMultiplier[Utils.GetHashPuid(player2)] = 0;
			}
			int num = GameOptionsManager.Instance.CurrentGameOptions.NumImpostors;
			int count = BAUPlugin.AllPlayerControls.Count;
			foreach (KeyValuePair<int, int> keyValuePair in new Dictionary<int, int>
			{
				{
					3,
					1
				},
				{
					5,
					2
				},
				{
					7,
					3
				}
			})
			{
				bool flag = count <= keyValuePair.Key;
				if (flag)
				{
					num = Math.Min(num, keyValuePair.Value);
					break;
				}
			}
			List<PlayerControl> Impostors = new List<PlayerControl>();
			List<PlayerControl> Crewmates = new List<PlayerControl>();
			Dictionary<RoleTypes, int> dictionary = new Dictionary<RoleTypes, int>
			{
				{
					(RoleTypes)5,
					0
				},
				{
					(RoleTypes)9,
					0
				},
				{
					(RoleTypes)18,
					0
				}
			};
			Dictionary<RoleTypes, int> dictionary2 = new Dictionary<RoleTypes, int>
			{
				{
					(RoleTypes)3,
					0
				},
				{
					(RoleTypes)2,
					0
				},
				{
					(RoleTypes)10,
					0
				},
				{
					(RoleTypes)8,
					0
				},
				{
					(RoleTypes)12,
					0
				}
			};
			Dictionary<RoleTypes, int>.KeyCollection keys = dictionary.Keys;
			Dictionary<RoleTypes, int>.KeyCollection keys2 = dictionary2.Keys;
			List<RoleTypes> list = new List<RoleTypes>(keys.Count + keys2.Count);
			list.AddRange(keys);
			list.AddRange(keys2);
			foreach (RoleTypes roleTypes in list)
			{
				bool flag2 = RoleManagerPatch.IsImpostorRole(roleTypes);
				if (flag2)
				{
					dictionary[roleTypes] = GameOptionsManager.Instance.CurrentGameOptions.RoleOptions.GetNumPerGame(roleTypes);
				}
				else
				{
					dictionary2[roleTypes] = GameOptionsManager.Instance.CurrentGameOptions.RoleOptions.GetNumPerGame(roleTypes);
				}
			}
			List<PlayerControl> list2 = (from player in BAUPlugin.AllPlayerControls
			where !Impostors.Contains(player) && !Crewmates.Contains(player) && !player.roleAssigned
			select player).ToList<PlayerControl>();
			int i = list2.Count;
			while (i > 1)
			{
				i--;
				int index = RoleManagerPatch.random.Next(i + 1);
				PlayerControl value = list2[index];
				list2[index] = list2[i];
				list2[i] = value;
			}
			foreach (PlayerControl playerControl in list2)
			{
				bool flag3 = !(playerControl == null) && !playerControl.roleAssigned;
				if (flag3)
				{
					bool flag4 = Impostors.Count < num && RoleManagerPatch.RNG() > RoleManagerPatch.ImpostorMultiplier[Utils.GetHashPuid(playerControl)];
					if (flag4)
					{
						foreach (KeyValuePair<RoleTypes, int> keyValuePair2 in RoleManagerPatch.Shuffle<RoleTypes, int>(dictionary))
						{
							bool flag5 = RoleManagerPatch.RNG() <= GameOptionsManager.Instance.CurrentGameOptions.RoleOptions.GetChancePerGame(keyValuePair2.Key) && keyValuePair2.Value > 0;
							if (flag5)
							{
								Dictionary<string, int> impostorMultiplier = RoleManagerPatch.ImpostorMultiplier;
								string hashPuid = Utils.GetHashPuid(playerControl);
								Dictionary<string, int> dictionary3 = impostorMultiplier;
								string key = hashPuid;
								dictionary3[key] += 15;
								Dictionary<RoleTypes, int> dictionary4 = dictionary;
								RoleTypes key2 = keyValuePair2.Key;
								int num2 = dictionary4[key2];
								dictionary4[key2] = num2 - 1;
								Impostors.Add(playerControl);
								playerControl.RpcSetRole(keyValuePair2.Key, false);
								bool flag6 = BetterGameSettings.DesyncRoles.GetBool() && keyValuePair2.Key != (RoleTypes)9;
								if (flag6)
								{
									List<MessageWriter> list3 = AmongUsClient.Instance.StartRpcDesync(playerControl.NetId, 44, 0, playerControl.GetClientId(), RoleManagerPatch.clientCheck);
									list3.ForEach(delegate(MessageWriter mW)
									{
										mW.Write(1);
									});
									list3.ForEach(delegate(MessageWriter mW)
									{
										mW.Write(false);
									});
									AmongUsClient.Instance.FinishRpcDesync(list3);
								}
								Logger.LogPrivate("Assigned " + keyValuePair2.Key.GetRoleName() + " role to " + playerControl.Data.PlayerName, "RoleManager", false);
								break;
							}
						}
						bool flag7 = !Impostors.Contains(playerControl);
						if (flag7)
						{
							Dictionary<string, int> impostorMultiplier2 = RoleManagerPatch.ImpostorMultiplier;
							string hashPuid2 = Utils.GetHashPuid(playerControl);
							Dictionary<string, int> dictionary3 = impostorMultiplier2;
							string key = hashPuid2;
							dictionary3[key] += 15;
							Impostors.Add(playerControl);
							playerControl.RpcSetRole((RoleTypes)1, false);
							Logger.LogPrivate("Assigned " + ((RoleTypes)1).GetRoleName() + " role to " + playerControl.Data.PlayerName, "RoleManager", false);
						}
					}
					else
					{
						foreach (KeyValuePair<RoleTypes, int> keyValuePair3 in RoleManagerPatch.Shuffle<RoleTypes, int>(dictionary2))
						{
							bool flag8 = RoleManagerPatch.RNG() <= GameOptionsManager.Instance.CurrentGameOptions.RoleOptions.GetChancePerGame(keyValuePair3.Key) && keyValuePair3.Value > 0;
							if (flag8)
							{
								RoleManagerPatch.ImpostorMultiplier[Utils.GetHashPuid(playerControl)] = 0;
								Dictionary<RoleTypes, int> dictionary5 = dictionary2;
								RoleTypes key3 = keyValuePair3.Key;
								int num3 = dictionary5[key3];
								dictionary5[key3] = num3 - 1;
								Crewmates.Add(playerControl);
								playerControl.RpcSetRole(keyValuePair3.Key, false);
								bool flag9 = BetterGameSettings.DesyncRoles.GetBool() && keyValuePair3.Key != (RoleTypes)8;
								if (flag9)
								{
									List<MessageWriter> list4 = AmongUsClient.Instance.StartRpcDesync(playerControl.NetId, 44, 0, playerControl.GetClientId(), RoleManagerPatch.clientCheck);
									list4.ForEach(delegate(MessageWriter mW)
									{
										mW.Write(0);
									});
									list4.ForEach(delegate(MessageWriter mW)
									{
										mW.Write(false);
									});
									AmongUsClient.Instance.FinishRpcDesync(list4);
								}
								Logger.LogPrivate("Assigned " + keyValuePair3.Key.GetRoleName() + " role to " + playerControl.Data.PlayerName, "RoleManager", false);
								break;
							}
						}
						bool flag10 = !Crewmates.Contains(playerControl);
						if (flag10)
						{
							RoleManagerPatch.ImpostorMultiplier[Utils.GetHashPuid(playerControl)] = 0;
							Crewmates.Add(playerControl);
							playerControl.RpcSetRole(0, false);
							Logger.LogPrivate("Assigned " + ((RoleTypes)0).GetRoleName() + " role to " + playerControl.Data.PlayerName, "RoleManager", false);
						}
					}
				}
			}
			RoleManagerPatch.SetPlayerRole.Clear();
			Logger.LogHeader("Better Role Assignment Has Finished", "RoleManager", false, true);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00005274 File Offset: 0x00003474
		internal static void HideAndSeekBetterRoleAssignment()
		{
			Logger.LogHeader("Better Role Assignment Has Started", "RoleManager", false, true);
			OptionIntItem hideAndSeekImpNum = BetterGameSettings.HideAndSeekImpNum;
			int num = (hideAndSeekImpNum != null) ? hideAndSeekImpNum.GetInt() : 1;
			bool flag = num > BAUPlugin.AllPlayerControls.Count;
			if (flag)
			{
				num = BAUPlugin.AllPlayerControls.Count;
			}
			List<NetworkedPlayerInfo> Impostors = new List<NetworkedPlayerInfo>();
			List<NetworkedPlayerInfo> Crewmates = new List<NetworkedPlayerInfo>();
			int[] array = new int[5];
			array[0] = GameOptionsManager.Instance.currentHideNSeekGameOptions.ImpostorPlayerID;
			int num2 = 1;
			OptionPlayerItem hideAndSeekImp = BetterGameSettingsTemp.HideAndSeekImp2;
			array[num2] = ((hideAndSeekImp != null) ? hideAndSeekImp.GetInt() : -1);
			int num3 = 2;
			OptionPlayerItem hideAndSeekImp2 = BetterGameSettingsTemp.HideAndSeekImp3;
			array[num3] = ((hideAndSeekImp2 != null) ? hideAndSeekImp2.GetInt() : -1);
			int num4 = 3;
			OptionPlayerItem hideAndSeekImp3 = BetterGameSettingsTemp.HideAndSeekImp4;
			array[num4] = ((hideAndSeekImp3 != null) ? hideAndSeekImp3.GetInt() : -1);
			int num5 = 4;
			OptionPlayerItem hideAndSeekImp4 = BetterGameSettingsTemp.HideAndSeekImp5;
			array[num5] = ((hideAndSeekImp4 != null) ? hideAndSeekImp4.GetInt() : -1);
			int[] array2 = array;
			for (int i = 0; i < num; i++)
			{
				int num6 = array2[i];
				bool flag2 = num6 >= 0;
				if (flag2)
				{
					PlayerControl playerControl = Utils.PlayerFromPlayerId(num6);
					bool flag3 = playerControl != null && Impostors.Count < num;
					if (flag3)
					{
						Impostors.Add(playerControl.Data);
						Logger.LogPrivate("Settings Assigned " + ((RoleTypes)1).GetRoleName() + " role to " + playerControl.Data.PlayerName, "RoleManager", false);
					}
				}
			}
			System.Collections.Generic.List<NetworkedPlayerInfo> CrewAndImps()
			{
				System.Collections.Generic.List<NetworkedPlayerInfo> result = new System.Collections.Generic.List<NetworkedPlayerInfo>();
				result.AddRange(Impostors);
				result.AddRange(Crewmates);
				return result;
			}
			List<PlayerControl> list = (from player in BAUPlugin.AllPlayerControls
			where !CrewAndImps().Contains(player.Data)
			select player).ToList<PlayerControl>();
			int j = list.Count;
			while (j > 1)
			{
				j--;
				int index = RoleManagerPatch.random.Next(j + 1);
				PlayerControl value = list[index];
				list[index] = list[j];
				list[j] = value;
			}
			foreach (PlayerControl playerControl2 in list)
			{
				bool flag4 = !(playerControl2 == null) && !playerControl2.roleAssigned;
				if (flag4)
				{
					bool flag5 = Impostors.Count < num;
					if (flag5)
					{
						Impostors.Add(playerControl2.Data);
						Logger.LogPrivate("Assigned " + ((RoleTypes)1).GetRoleName() + " role to " + playerControl2.Data.PlayerName, "RoleManager", false);
					}
					else
					{
						Crewmates.Add(playerControl2.Data);
						Logger.LogPrivate("Assigned " + ((RoleTypes)3).GetRoleName() + " role to " + playerControl2.Data.PlayerName, "RoleManager", false);
					}
				}
			}
			foreach (NetworkedPlayerInfo networkedPlayerInfo in Impostors)
			{
				Utils.PlayerFromPlayerId((int)networkedPlayerInfo.PlayerId).RpcSetRole((RoleTypes)1, false);
			}
			foreach (NetworkedPlayerInfo networkedPlayerInfo2 in Crewmates)
			{
				Utils.PlayerFromPlayerId((int)networkedPlayerInfo2.PlayerId).RpcSetRole((RoleTypes)3, false);
			}
			Logger.LogHeader("Better Role Assignment Has Finished", "RoleManager", false, true);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00005648 File Offset: 0x00003848
		[HarmonyPatch("AssignRoleOnDeath")]
		[HarmonyPrefix]
		internal static bool AssignRoleOnDeath_Prefix([HarmonyArgument(0)] PlayerControl player)
		{
			Dictionary<RoleTypes, int> dictionary = new Dictionary<RoleTypes, int>
			{
				{
					(RoleTypes)4,
					0
				}
			};
			List<RoleTypes> list = dictionary.Keys.ToList<RoleTypes>();
			foreach (RoleTypes roleTypes in list)
			{
				dictionary[roleTypes] = GameOptionsManager.Instance.CurrentGameOptions.RoleOptions.GetNumPerGame(roleTypes);
			}
			foreach (PlayerControl player2 in from pc in BAUPlugin.AllPlayerControls
			where !pc.IsAlive()
			select pc)
			{
				for (int i = 0; i < list.Count; i++)
				{
					bool flag = player2.Is(list[i]);
					if (flag)
					{
						Dictionary<RoleTypes, int> dictionary2 = dictionary;
						RoleTypes key = list[i];
						int num = dictionary2[key];
						dictionary2[key] = num - 1;
					}
				}
			}
			foreach (KeyValuePair<RoleTypes, int> keyValuePair in RoleManagerPatch.Shuffle<RoleTypes, int>(dictionary))
			{
				bool flag2 = (!player.IsImpostorTeam() || keyValuePair.Key != (RoleTypes)4) && keyValuePair.Value > 0 && RoleManagerPatch.RNG() <= GameOptionsManager.Instance.CurrentGameOptions.RoleOptions.GetChancePerGame(keyValuePair.Key);
				if (flag2)
				{
					player.RpcSetRole(keyValuePair.Key, false);
					bool @bool = BetterGameSettings.DesyncRoles.GetBool();
					if (@bool)
					{
						List<MessageWriter> list2 = AmongUsClient.Instance.StartRpcDesync(player.NetId, 44, 0, player.GetClientId(), RoleManagerPatch.clientCheck);
						List<MessageWriter> list3 = list2;
						Action<MessageWriter> action = delegate(MessageWriter mW)
						{
							mW.Write((byte)player.Data.Role.DefaultGhostRole);
						};
						Action<MessageWriter> action2 = action;
						list3.ForEach(action2);
						list2.ForEach(delegate(MessageWriter mW)
						{
							mW.Write(false);
						});
						AmongUsClient.Instance.FinishRpcDesync(list2);
					}
					return false;
				}
			}
			player.RpcSetRole(player.Data.RoleType, false);
			return false;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00005938 File Offset: 0x00003B38
		private static bool IsImpostorRole(RoleTypes role)
		{
			bool flag = (int)role <= 5;
			if (flag)
			{
				bool flag2 = role != (RoleTypes)1 && role != (RoleTypes)5;
				if (flag2)
				{
					goto IL_40;
				}
			}
			else
			{
				bool flag3 = role != (RoleTypes)9 && role != (RoleTypes)18;
				if (flag3)
				{
					goto IL_40;
				}
			}
			return true;
			IL_40:
			return false;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000598C File Offset: 0x00003B8C
		private static Dictionary<TKey, TValue> Shuffle< TKey,  TValue>(Dictionary<TKey, TValue> dictionary)
		{
			List<TKey> list = dictionary.Keys.ToList<TKey>();
			for (int i = list.Count - 1; i > 0; i--)
			{
				int index = RoleManagerPatch.random.Next(0, i + 1);
				TKey value = list[i];
				list[i] = list[index];
				list[index] = value;
			}
			Dictionary<TKey, TValue> dictionary2 = new Dictionary<TKey, TValue>();
			foreach (TKey key in list)
			{
				dictionary2[key] = dictionary[key];
			}
			return dictionary2;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00005A50 File Offset: 0x00003C50
		internal static int RNG()
		{
			bool flag = BetterGameSettings.RoleRandomizer.GetStringValue() == 1;
			int result;
			if (flag)
			{
				result = UnityEngine.Random.Range(0, 100);
			}
			else
			{
				result = new System.Random().Next(0, 100);
			}
			return result;
		}

		// Token: 0x0400002B RID: 43
		internal static Dictionary<PlayerControl, RoleTypes> SetPlayerRole = new Dictionary<PlayerControl, RoleTypes>();

		// Token: 0x0400002C RID: 44
		internal static Dictionary<string, int> ImpostorMultiplier = new Dictionary<string, int>();

		// Token: 0x0400002D RID: 45
		private static readonly System.Random random = new System.Random();

		// Token: 0x0400002E RID: 46
		private static readonly Func<ClientData, bool> clientCheck = delegate(ClientData clientData)
		{
			bool flag = clientData == null;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				ExtendedPlayerInfo extendedPlayerInfo = clientData.BetterData();
				result = !((extendedPlayerInfo != null) ? new bool?(extendedPlayerInfo.IsVerifiedBetterUser) : null).GetValueOrDefault();
			}
			return result;
		};
	}
}
