using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Managers;
using BetterAmongUs.Mono;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000068 RID: 104
	[RegisterRPCHandler]
	internal sealed class CheckNameHandler : RPCHandler
	{
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600023F RID: 575 RVA: 0x00011E60 File Offset: 0x00010060
		internal override byte CallId
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00011E74 File Offset: 0x00010074
		
		internal override bool HandleAntiCheatCancel(PlayerControl sender, MessageReader reader)
		{
			bool flag = !GameState.IsHost;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				string str = reader.ReadString();
				bool flag2 = sender.DataIsCollected() && sender.BetterData().AntiCheatInfo.HasSetName && !GameState.IsLocalGame && GameState.IsVanillaServer;
				if (flag2)
				{
					bool flag3 = BetterNotificationManager.NotifyCheat(sender, base.GetFormatSetText(), "", true, false);
					if (flag3)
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
