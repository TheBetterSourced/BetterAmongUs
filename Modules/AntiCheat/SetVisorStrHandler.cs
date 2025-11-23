using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000098 RID: 152
	[RegisterRPCHandler]
	internal sealed class SetVisorStrHandler : RPCHandler
	{
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060002CC RID: 716 RVA: 0x00013E8C File Offset: 0x0001208C
		internal override byte CallId
		{
			get
			{
				return 42;
			}
		}
	}
}
