using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000097 RID: 151
	[RegisterRPCHandler]
	internal sealed class SetVisorHandler : RPCHandler
	{
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060002CA RID: 714 RVA: 0x00013E6C File Offset: 0x0001206C
		internal override byte CallId
		{
			get
			{
				return 36;
			}
		}
	}
}
