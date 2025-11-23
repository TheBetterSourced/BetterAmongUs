using System;
using System.Collections;
using System.Linq;
using System.Runtime.CompilerServices;
using BepInEx.Unity.IL2CPP.Utils;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Structs;
using BetterAmongUs.Modules;
using BetterAmongUs.Modules.AntiCheat;
using BetterAmongUs.Mono;
using BetterAmongUs.Network;
using HarmonyLib;
using Hazel;
using InnerNet;
using UnityEngine;

namespace BetterAmongUs.Managers
{
	// Token: 0x020000A8 RID: 168
	
	
	internal class NetworkManager
	{
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600030A RID: 778 RVA: 0x000153D0 File Offset: 0x000135D0
		internal static InnerNetClient InnerNetClient
		{
			get
			{
				return AmongUsClient.Instance;
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x000153E8 File Offset: 0x000135E8
		internal static void SendToServer(MessageWriter writer)
		{
			try
			{
				NetworkManager.StreamlineMessage(writer, writer.SendOption);
			}
			catch (System.Exception ex)
			{
				Logger.Error(ex, "NetworkManager", false, true);
			}
			finally
			{
				InnerNetClient innerNetClient = NetworkManager.InnerNetClient;
				bool flag = ((innerNetClient != null) ? innerNetClient.connection : null) != null;
				if (flag)
				{
					SendErrors sendErrors = NetworkManager.InnerNetClient.connection.Send(writer);
					bool flag2 = !GameState.IsFreePlay;
					if (flag2)
					{
						NetworkManager.InnerNetClient.EnqueueDisconnect((DisconnectReasons)17, "Failed to send message: " + sendErrors.ToString());
					}
				}
				else
				{
					InnerNetClient innerNetClient2 = NetworkManager.InnerNetClient;
					bool flag3 = innerNetClient2 != null;
					if (flag3)
					{
						innerNetClient2.EnqueueDisconnect((DisconnectReasons)8, "InnerNetClient.connection is null");
					}
				}
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x000154D0 File Offset: 0x000136D0
		internal static void StreamlineMessage(MessageWriter writer, SendOption sendOption)
		{
			bool flag = !NetworkManager.InnerNetClient.InOnlineScene;
			if (!flag)
			{
				foreach (MessageReader messageReader in writer.ToReaders())
				{
					bool flag2 = messageReader.Tag == 5 || messageReader.Tag == 6;
					if (flag2)
					{
						NetworkManager.ReadData(messageReader, sendOption);
						messageReader.Recycle();
					}
				}
			}
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0001553C File Offset: 0x0001373C
		internal static void ReadData(MessageReader reader, SendOption sendOption)
		{
			byte tag = reader.Tag;
			reader.ReadInt32();
			int targetId = -1;
			bool flag = tag == 6;
			if (flag)
			{
				targetId = reader.ReadPackedInt32();
			}
			foreach (MessageReader messageReader in reader.ToReadersNewBuffer())
			{
				bool flag2 = messageReader.Tag == 2;
				if (flag2)
				{
					RPCData rpcdata = NetworkManager.ReadRpc(MessageReader.Get(messageReader), tag, targetId);
					NetworkManager.HandleInnerNetObject(rpcdata.Sender, (byte)rpcdata.CalledRpc, rpcdata.Reader);
				}
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x000155CC File Offset: 0x000137CC
		internal static RPCData ReadRpc(MessageReader reader, byte flag, int targetId)
		{
			uint num = reader.ReadPackedUInt32();
			byte callId = reader.ReadByte();
			return new RPCData(AmongUsClient.Instance.FindObjectByNetId<InnerNetObject>(num), (SendOption)flag, targetId, (RpcCalls)callId, reader);
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00015600 File Offset: 0x00013800
		public static void HandleGameData(MessageReader parentReader)
		{
			try
			{
				while (parentReader.Position < parentReader.Length)
				{
					MessageReader reader = parentReader.ReadMessageAsNewBuffer();
					InnerNetClient innerNetClient = NetworkManager.InnerNetClient;
					int msgNum = innerNetClient.msgNum;
					innerNetClient.msgNum = msgNum + 1;
					int msgNum2 = msgNum;
					MonoBehaviourExtensions.StartCoroutine(NetworkManager.InnerNetClient, NetworkManager.HandleGameDataInner(reader, msgNum2));
					RPCHandler.HandleRPC(parentReader.Tag, null, MessageReader.Get(parentReader), HandlerFlag.HandleGameDataTag);
				}
			}
			finally
			{
				parentReader.Recycle();
			}
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0001568C File Offset: 0x0001388C
		private static IEnumerator HandleGameDataInner(MessageReader reader, int msgNum)
		{
			yield break;
		}

		// Token: 0x06000311 RID: 785 RVA: 0x000156A2 File Offset: 0x000138A2
		private static IEnumerator HandleObjectDeserialization(MessageReader reader, int msgNum, int initialAttemptCount)
		{
			yield break;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x000156BF File Offset: 0x000138BF
		private static IEnumerator HandleRpcCall(MessageReader reader, int msgNum, int initialAttemptCount)
		{
			yield break;
		}

		// Token: 0x06000313 RID: 787 RVA: 0x000156DC File Offset: 0x000138DC
		private static IEnumerator HandleObjectDestruction(MessageReader reader)
		{
			yield break;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x000156EB File Offset: 0x000138EB
		private static IEnumerator HandleClientReady(MessageReader reader)
		{
			yield break;
		}

		// Token: 0x06000315 RID: 789 RVA: 0x000156FC File Offset: 0x000138FC
		private static void HandleSceneChange(MessageReader reader)
		{
			int num = reader.ReadPackedInt32();
			ClientData clientData = NetworkManager.InnerNetClient.FindClientById(num);
			string text = reader.ReadString();
			bool flag = clientData != null && !string.IsNullOrWhiteSpace(text);
			if (flag)
			{
				NetworkManager.InnerNetClient.StartCoroutine(NetworkManager.InnerNetClient.CoOnPlayerChangedScene(clientData, text));
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 2);
				defaultInterpolatedStringHandler.AppendLiteral("Couldn't find client ");
				defaultInterpolatedStringHandler.AppendFormatted<int>(num);
				defaultInterpolatedStringHandler.AppendLiteral(" to change scene to ");
				defaultInterpolatedStringHandler.AppendFormatted(text);
				Debug.Log(defaultInterpolatedStringHandler.ToStringAndClear());
				reader.Recycle();
			}
		}

		// Token: 0x06000316 RID: 790 RVA: 0x000157A2 File Offset: 0x000139A2
		private static IEnumerator HandleXboxDeclareXuid(MessageReader reader)
		{
			yield break;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x000157B4 File Offset: 0x000139B4
		private static void HandleInvalidTag(MessageReader reader)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 4);
			defaultInterpolatedStringHandler.AppendLiteral("Bad tag ");
			defaultInterpolatedStringHandler.AppendFormatted<byte>(reader.Tag);
			defaultInterpolatedStringHandler.AppendLiteral(" at ");
			defaultInterpolatedStringHandler.AppendFormatted<int>(reader.Offset);
			defaultInterpolatedStringHandler.AppendLiteral("+");
			defaultInterpolatedStringHandler.AppendFormatted<int>(reader.Position);
			defaultInterpolatedStringHandler.AppendLiteral("=");
			defaultInterpolatedStringHandler.AppendFormatted<int>(reader.Length);
			defaultInterpolatedStringHandler.AppendLiteral(": ");
			Logger.Warning(defaultInterpolatedStringHandler.ToStringAndClear() + string.Join<byte>(" ", reader.Buffer.Take(128)), "NetworkManager", false, true);
			reader.Recycle();
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00015880 File Offset: 0x00013A80
		private static bool HandleInnerNetObject(InnerNetObject netObj, byte callId, MessageReader reader)
		{
			PlayerControl playerControl = netObj as PlayerControl;
			bool flag = playerControl != null;
			if (flag)
			{
				bool flag2 = !NetworkManager.PlayerRpc(playerControl, callId, reader);
				if (flag2)
				{
					return false;
				}
			}
			else
			{
				PlayerPhysics playerPhysics = netObj as PlayerPhysics;
				bool flag3 = playerPhysics != null && !NetworkManager.PlayerRpc(playerPhysics.myPlayer, callId, reader);
				if (flag3)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000319 RID: 793 RVA: 0x000158F0 File Offset: 0x00013AF0
		internal static bool PlayerRpc(PlayerControl player, byte callId, MessageReader reader)
		{
			bool flag = player.BetterData() != null;
			if (flag)
			{
				ExtendedAntiCheatInfo antiCheatInfo = player.BetterData().AntiCheatInfo;
				int rpcsentPS = antiCheatInfo.RPCSentPS;
				antiCheatInfo.RPCSentPS = rpcsentPS + 1;
				bool flag2 = player.BetterData().AntiCheatInfo.RPCSentPS >= 50;
				if (flag2)
				{
					return false;
				}
			}
			BetterAntiCheat.HandleCheatRPCBeforeCheck(player, callId, reader);
			bool flag3 = !BetterAntiCheat.CheckCancelRPC(player, callId, reader);
			bool result;
			if (flag3)
			{
				bool flag4 = !player.IsLocalPlayer();
				if (flag4)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 3);
					defaultInterpolatedStringHandler.AppendLiteral("RPC canceled by Anti-Cheat: ");
					defaultInterpolatedStringHandler.AppendFormatted(Enum.GetName<RpcCalls>((RpcCalls)callId));
					defaultInterpolatedStringHandler.AppendFormatted(Enum.GetName<CustomRPC>((CustomRPC)callId));
					defaultInterpolatedStringHandler.AppendLiteral(" - ");
					defaultInterpolatedStringHandler.AppendFormatted<byte>(callId);
					Logger.LogCheat(defaultInterpolatedStringHandler.ToStringAndClear(), "AntiCheat", false, true);
				}
				result = false;
			}
			else
			{
				BetterAntiCheat.CheckRPC(player, callId, reader);
				BetterAntiCheat.HandleRPC(player, callId, reader);
				result = true;
			}
			return result;
		}

		// Token: 0x02000156 RID: 342
		
		[HarmonyPatch(typeof(ShipStatus), "UpdateSystem", new Type[]
		{
			typeof(SystemTypes),
			typeof(PlayerControl),
			typeof(MessageReader)
		})]
		internal static class MessageReaderUpdateSystemPatch
		{
			// Token: 0x060006EF RID: 1775 RVA: 0x00024FB0 File Offset: 0x000231B0
			
			internal static bool Prefix([HarmonyArgument(0)] SystemTypes systemType, [HarmonyArgument(1)] PlayerControl player, [HarmonyArgument(2)] MessageReader reader)
			{
				ExtendedAntiCheatInfo antiCheatInfo = player.BetterData().AntiCheatInfo;
				int rpcsentPS = antiCheatInfo.RPCSentPS;
				antiCheatInfo.RPCSentPS = rpcsentPS + 1;
				return player.BetterData().AntiCheatInfo.RPCSentPS < 50 && BetterAntiCheat.RpcUpdateSystemCheck(player, systemType, reader);
			}
		}
	}
}
