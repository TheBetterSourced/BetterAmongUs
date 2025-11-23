using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Managers;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000086 RID: 134
	[RegisterRPCHandler]
	internal sealed class SendQuickChatHandler : RPCHandler
	{
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0001389C File Offset: 0x00011A9C
		internal override byte CallId
		{
			get
			{
				return 33;
			}
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x000138B0 File Offset: 0x00011AB0
		
		internal override void HandleAntiCheat(PlayerControl sender, MessageReader reader)
		{
			bool flag = ((sender.IsAlive() && GameState.IsInGamePlay && !GameState.IsMeeting && !GameState.IsExilling) || reader.BytesRemaining == 0) && BetterNotificationManager.NotifyCheat(sender, base.GetFormatActionText(), "", true, reader.BytesRemaining == 0);
			if (flag)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 5);
				defaultInterpolatedStringHandler.AppendFormatted<bool>(sender.IsAlive());
				defaultInterpolatedStringHandler.AppendLiteral(" && ");
				defaultInterpolatedStringHandler.AppendFormatted<bool>(GameState.IsInGamePlay);
				defaultInterpolatedStringHandler.AppendLiteral(" && ");
				defaultInterpolatedStringHandler.AppendFormatted<bool>(!GameState.IsMeeting);
				defaultInterpolatedStringHandler.AppendLiteral(" && ");
				defaultInterpolatedStringHandler.AppendFormatted<bool>(!GameState.IsExilling);
				defaultInterpolatedStringHandler.AppendLiteral(" || ");
				defaultInterpolatedStringHandler.AppendFormatted<bool>(reader.BytesRemaining == 0);
				base.LogRpcInfo(defaultInterpolatedStringHandler.ToStringAndClear(), null);
			}
		}
	}
}
