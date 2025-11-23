using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x020000A3 RID: 163
	[RegisterRPCHandler]
	internal sealed class UseZiplineHandler : RPCHandler
	{
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x000149A8 File Offset: 0x00012BA8
		internal override byte CallId
		{
			get
			{
				return 52;
			}
		}
	}
}
