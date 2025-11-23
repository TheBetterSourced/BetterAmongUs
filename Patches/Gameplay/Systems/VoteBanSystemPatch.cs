using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Managers;
using BetterAmongUs.Modules;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using InnerNet;

namespace BetterAmongUs.Patches.Gameplay.Systems
{
	// Token: 0x02000029 RID: 41
	
	
	[HarmonyPatch(typeof(VoteBanSystem))]
	internal static class VoteBanSystemPatch
	{
		// Token: 0x06000091 RID: 145 RVA: 0x00007A78 File Offset: 0x00005C78
		[HarmonyPatch("AddVote")]
		[HarmonyPrefix]
		private static bool AddVote_Prefix(VoteBanSystem __instance, int srcClient, int clientId)
		{
			bool flag = !GameState.IsHost;
			bool result;
			if (flag)
			{
				VoteBanSystemPatch.DoLog = true;
				result = true;
			}
			else
			{
				VoteBanSystemPatch.Closure closure;
				closure.client = Utils.ClientFromClientId(srcClient);
				bool flag2 = closure.client == null;
				if (flag2)
				{
					result = false;
				}
				else
				{
					bool flag3 = closure.client.Id == AmongUsClient.Instance.GetHost().Id;
					if (flag3)
					{
						result = true;
					}
					else
					{
						bool isLobby = GameState.IsLobby;
						if (isLobby)
						{
							VoteBanSystemPatch._TryFlagPlayer(ref closure);
							result = false;
						}
						else
						{
							List<ValueTuple<int, ValueTuple<ushort, string>>> list;
							bool flag4 = !VoteBanSystemPatch._voteData.TryGetValue(__instance, out list);
							if (flag4)
							{
								VoteBanSystemPatch._voteData.Clear();
								list = (VoteBanSystemPatch._voteData[__instance] = new List<ValueTuple<int, ValueTuple<ushort, string>>>());
							}
							bool flag5 = string.IsNullOrEmpty(closure.client.ProductUserId) && string.IsNullOrEmpty(closure.client.FriendCode);
							if (flag5)
							{
								VoteBanSystemPatch.DoLog = true;
								result = true;
							}
							else
							{
								ushort hashUInt = Utils.GetHashUInt16(closure.client.ProductUserId);
								foreach (ValueTuple<int, ValueTuple<ushort, string>> valueTuple in list)
								{
									ValueTuple<ushort, string> item = valueTuple.Item2;
									int item2 = valueTuple.Item1;
									ushort item3 = item.Item1;
									string item4 = item.Item2;
									bool flag6 = item2 == clientId && (item3 == hashUInt || (!string.IsNullOrEmpty(closure.client.FriendCode) && item4 == closure.client.FriendCode));
									if (flag6)
									{
										return false;
									}
								}
								list.Add(new ValueTuple<int, ValueTuple<ushort, string>>(clientId, new ValueTuple<ushort, string>(hashUInt, closure.client.FriendCode)));
								VoteBanSystemPatch.DoLog = true;
								result = true;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00007C64 File Offset: 0x00005E64
		[HarmonyPatch("AddVote")]
		[HarmonyPostfix]
		private static void AddVote_Postfix(VoteBanSystem __instance, int srcClient, int clientId)
		{
			bool doLog = VoteBanSystemPatch.DoLog;
			if (doLog)
			{
				VoteBanSystemPatch.LogVote(__instance, srcClient, clientId);
				VoteBanSystemPatch.DoLog = false;
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00007C8C File Offset: 0x00005E8C
		private static void LogVote(VoteBanSystem voteBanSystem, int srcClient, int clientId)
		{
			ClientData clientData = Utils.ClientFromClientId(srcClient);
			ClientData clientData2 = Utils.ClientFromClientId(clientId);
			int value = 0;
			int value2 = 0;
			Il2CppStructArray<int> il2CppStructArray;
			bool flag = voteBanSystem.Votes.TryGetValue(clientId, out il2CppStructArray);
			if (flag)
			{
				value = il2CppStructArray.Count((int v) => v != 0);
				value2 = il2CppStructArray.Length;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(104, 4);
			PlayerControl character = clientData.Character;
			defaultInterpolatedStringHandler.AppendFormatted(((character != null) ? character.GetPlayerNameAndColor() : null) ?? clientData.PlayerName);
			defaultInterpolatedStringHandler.AppendLiteral(" ");
			defaultInterpolatedStringHandler.AppendLiteral("voted to kick ");
			PlayerControl character2 = clientData2.Character;
			defaultInterpolatedStringHandler.AppendFormatted(((character2 != null) ? character2.GetPlayerNameAndColor() : null) ?? clientData2.PlayerName);
			defaultInterpolatedStringHandler.AppendLiteral(" ");
			defaultInterpolatedStringHandler.AppendLiteral("<#6F6F6F>(</color><#FFFFFF>");
			defaultInterpolatedStringHandler.AppendFormatted<int>(value);
			defaultInterpolatedStringHandler.AppendLiteral("</color><#6F6F6F>/</color><#FFFFFF>");
			defaultInterpolatedStringHandler.AppendFormatted<int>(value2);
			defaultInterpolatedStringHandler.AppendLiteral("</color><#6F6F6F>)</color>");
			Logger.InGame(defaultInterpolatedStringHandler.ToStringAndClear(), false);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00007DC8 File Offset: 0x00005FC8
		[CompilerGenerated]
		internal static void _TryFlagPlayer(ref VoteBanSystemPatch.Closure A_0)
		{
			PlayerControl character = A_0.client.Character;
			bool flag = character != null;
			if (flag)
			{
				BetterNotificationManager.NotifyCheat(character, string.Format(Translator.GetString("AntiCheat.InvalidLobbyRPC", null, false, true, false), "VoteKick"), "", true, false);
			}
		}

		// Token: 0x04000051 RID: 81
		private static readonly Dictionary<VoteBanSystem, List<ValueTuple<int, ValueTuple<ushort, string>>>> _voteData = new Dictionary<VoteBanSystem, List<ValueTuple<int, ValueTuple<ushort, string>>>>();

		// Token: 0x04000052 RID: 82
		private static bool DoLog;

		// Token: 0x02000110 RID: 272
		
		internal struct Closure
		{
			// Token: 0x040001D6 RID: 470
			
			public ClientData client;
		}
	}
}
