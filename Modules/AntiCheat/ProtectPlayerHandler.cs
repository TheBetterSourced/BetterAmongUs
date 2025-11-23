using System;
using System.Runtime.CompilerServices;
using AmongUs.GameOptions;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Managers;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000080 RID: 128
	[RegisterRPCHandler]
	internal sealed class ProtectPlayerHandler : RPCHandler
	{
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000281 RID: 641 RVA: 0x00012D90 File Offset: 0x00010F90
		internal override byte CallId
		{
			get
			{
				return 45;
			}
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00012DA4 File Offset: 0x00010FA4
		
		internal override void HandleAntiCheat(PlayerControl sender, MessageReader reader)
		{
			bool flag = !sender.Is((RoleTypes)4) && BetterNotificationManager.NotifyCheat(sender, base.GetFormatActionText(), "", true, false);
			if (flag)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 1);
				defaultInterpolatedStringHandler.AppendFormatted<bool>(!sender.Is((RoleTypes)4));
				base.LogRpcInfo(defaultInterpolatedStringHandler.ToStringAndClear(), null);
			}
		}
	}
}
