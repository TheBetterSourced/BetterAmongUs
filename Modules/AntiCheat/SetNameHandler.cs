using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Managers;
using BetterAmongUs.Mono;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200008C RID: 140
	[RegisterRPCHandler]
	internal sealed class SetNameHandler : RPCHandler
	{
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x00013BD0 File Offset: 0x00011DD0
		internal override byte CallId
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00013BE4 File Offset: 0x00011DE4
		
		internal override bool HandleAntiCheatCancel(PlayerControl sender, MessageReader reader)
		{
			bool isHost = GameState.IsHost;
			bool result;
			if (isHost)
			{
				result = true;
			}
			else
			{
				reader.ReadUInt32();
				string str = reader.ReadString();
				bool flag = sender.DataIsCollected() && sender.BetterData().AntiCheatInfo.HasSetName && !GameState.IsLocalGame && GameState.IsVanillaServer;
				if (flag)
				{
					bool flag2 = BetterNotificationManager.NotifyCheat(sender, base.GetFormatSetText(), "", true, false);
					if (flag2)
					{
						Utils.AddChatPrivate(sender.GetPlayerNameAndColor() + " Has tried to change their name to '" + str + "' but has been undone!", "", false);
						Logger.LogCheat(sender.BetterData().RealName + " Has tried to change their name to '" + str + "' but has been undone!", "AntiCheat", false, true);
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 3);
						defaultInterpolatedStringHandler.AppendFormatted<bool>(sender.DataIsCollected());
						defaultInterpolatedStringHandler.AppendLiteral(" && ");
						defaultInterpolatedStringHandler.AppendFormatted<bool>(!GameState.IsLocalGame);
						defaultInterpolatedStringHandler.AppendLiteral(" && ");
						defaultInterpolatedStringHandler.AppendFormatted<bool>(GameState.IsVanillaServer);
						base.LogRpcInfo(defaultInterpolatedStringHandler.ToStringAndClear(), null);
					}
					result = false;
				}
				else
				{
					sender.BetterData().AntiCheatInfo.HasSetName = true;
					result = true;
				}
			}
			return result;
		}
	}
}
