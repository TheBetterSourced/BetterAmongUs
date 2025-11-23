using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Managers;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000070 RID: 112
	[RegisterRPCHandler]
	internal sealed class CloseDoorsOfTypeHandler : RPCHandler
	{
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000258 RID: 600 RVA: 0x000122C0 File Offset: 0x000104C0
		internal override byte CallId
		{
			get
			{
				return 27;
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x000122D4 File Offset: 0x000104D4
		
		internal override void HandleAntiCheat(PlayerControl sender, MessageReader reader)
		{
			bool flag = !sender.IsImpostorTeam() && BetterNotificationManager.NotifyCheat(sender, base.GetFormatActionText(), "", true, false);
			if (flag)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 1);
				defaultInterpolatedStringHandler.AppendFormatted<bool>(!sender.IsImpostorTeam());
				base.LogRpcInfo(defaultInterpolatedStringHandler.ToStringAndClear(), null);
			}
		}
	}
}
