using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200007C RID: 124
	[RegisterRPCHandler]
	internal sealed class LobbyTimeExpiringHandler : RPCHandler
	{
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000276 RID: 630 RVA: 0x00012A48 File Offset: 0x00010C48
		internal override byte CallId
		{
			get
			{
				return 60;
			}
		}
	}
}
