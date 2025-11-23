using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000081 RID: 129
	[RegisterRPCHandler]
	internal sealed class RejectShapeshiftHandler : RPCHandler
	{
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000284 RID: 644 RVA: 0x00012E0C File Offset: 0x0001100C
		internal override byte CallId
		{
			get
			{
				return 56;
			}
		}
	}
}
