using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Modules;
using BetterAmongUs.Mono;
using Hazel;

namespace BetterAmongUs.Network
{
	// Token: 0x02000040 RID: 64
	
	
	internal static class RPC
	{
		// Token: 0x060000D8 RID: 216 RVA: 0x00009EF4 File Offset: 0x000080F4
		internal static void RpcSetNameForTarget(PlayerControl player, string name, PlayerControl target)
		{
			bool flag = !GameState.IsHost;
			if (!flag)
			{
				MessageWriter messageWriter = AmongUsClient.Instance.StartRpcImmediately(player.NetId, (byte)6, (SendOption)1, target.GetClientId());
				messageWriter.Write(player.Data.NetId);
				messageWriter.Write(name);
				AmongUsClient.Instance.FinishRpcImmediately(messageWriter);
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00009F50 File Offset: 0x00008150
		internal static void RpcExile(PlayerControl player)
		{
			MessageWriter messageWriter = AmongUsClient.Instance.StartRpcImmediately(player.NetId, (byte)4, (SendOption)1, -1);
			AmongUsClient.Instance.FinishRpcImmediately(messageWriter);
			player.Exiled();
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00009F88 File Offset: 0x00008188
		internal static void HandleCustomRPC(PlayerControl player, byte callId, MessageReader oldReader)
		{
			bool flag = player == null || player.IsLocalPlayer() || player.Data == null || Enum.IsDefined(typeof(RpcCalls), callId);
			if (!flag)
			{
				bool flag2 = !Enum.IsDefined(typeof(CustomRPC), (int)callId);
				if (flag2)
				{
					bool flag3 = !Enum.IsDefined(typeof(CustomRPC), (int)callId);
					if (flag3)
					{
						try
						{
							bool flag4 = !GameState.IsHost && player.IsHost();
							if (flag4)
							{
								string @string = Translator.GetString("BAUMark", null, false, true, false);
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(76, 3);
								defaultInterpolatedStringHandler.AppendLiteral("<color=#278720>");
								defaultInterpolatedStringHandler.AppendFormatted(@string);
								defaultInterpolatedStringHandler.AppendLiteral("</color><color=#0ed400><b>");
								defaultInterpolatedStringHandler.AppendFormatted(Translator.GetString("BAU", null, false, true, false));
								defaultInterpolatedStringHandler.AppendLiteral("</b></color><color=#278720>");
								defaultInterpolatedStringHandler.AppendFormatted(@string);
								defaultInterpolatedStringHandler.AppendLiteral("</color>");
								string arg = defaultInterpolatedStringHandler.ToStringAndClear();
								Utils.DisconnectSelf(string.Format(Translator.GetString("ModdedLobbyMsg", null, false, true, false), arg), true);
							}
						}
						catch
						{
						}
					}
				}
				else
				{
					MessageReader reader = MessageReader.Get(oldReader);
					bool flag5 = callId == 151;
					if (flag5)
					{
						player.BetterData().HandshakeHandler.HandleSecretFromSender(reader);
					}
					else
					{
						bool flag6 = callId != 152;
						if (!flag6)
						{
							player.BetterData().HandshakeHandler.HandleSecretHashFromPlayer(reader);
						}
					}
				}
			}
		}
	}
}
