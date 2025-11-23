using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000078 RID: 120
	[RegisterRPCHandler]
	internal sealed class ExtendLobbyTimerHandler : RPCHandler
	{
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600026E RID: 622 RVA: 0x000127C8 File Offset: 0x000109C8
		internal override byte CallId
		{
			get
			{
				return 61;
			}
		}
	}
}
