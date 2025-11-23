using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000089 RID: 137
	[RegisterRPCHandler]
	internal sealed class SetHatStrHandler : RPCHandler
	{
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002AA RID: 682 RVA: 0x000139EC File Offset: 0x00011BEC
		internal override byte CallId
		{
			get
			{
				return 39;
			}
		}
	}
}
