using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000095 RID: 149
	[RegisterRPCHandler]
	internal sealed class SetStartCounterHandler : RPCHandler
	{
		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x00013E2C File Offset: 0x0001202C
		internal override byte CallId
		{
			get
			{
				return 18;
			}
		}
	}
}
