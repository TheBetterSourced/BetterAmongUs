using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200008E RID: 142
	[RegisterRPCHandler]
	internal sealed class SetNamePlateStrHandler : RPCHandler
	{
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x00013D4C File Offset: 0x00011F4C
		internal override byte CallId
		{
			get
			{
				return 43;
			}
		}
	}
}
