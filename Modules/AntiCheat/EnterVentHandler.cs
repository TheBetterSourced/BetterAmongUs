using System;
using System.Runtime.CompilerServices;
using AmongUs.GameOptions;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Managers;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000075 RID: 117
	[RegisterRPCHandler]
	internal sealed class EnterVentHandler : RPCHandler
	{
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000266 RID: 614 RVA: 0x000126DC File Offset: 0x000108DC
		internal override byte CallId
		{
			get
			{
				return 19;
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x000126F0 File Offset: 0x000108F0
		
		internal override void HandleAntiCheat(PlayerControl sender, MessageReader reader)
		{
			bool flag = !sender.IsImpostorTeam() && !sender.Is((RoleTypes)3) && BetterNotificationManager.NotifyCheat(sender, base.GetFormatActionText(), "", true, false);
			if (flag)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 2);
				defaultInterpolatedStringHandler.AppendFormatted<bool>(sender.IsImpostorTeam());
				defaultInterpolatedStringHandler.AppendLiteral(" && ");
				defaultInterpolatedStringHandler.AppendFormatted<bool>(!sender.Is((RoleTypes)3));
				base.LogRpcInfo(defaultInterpolatedStringHandler.ToStringAndClear(), null);
			}
		}
	}
}
