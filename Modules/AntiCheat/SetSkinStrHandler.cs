using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000094 RID: 148
	[RegisterRPCHandler]
	internal sealed class SetSkinStrHandler : RPCHandler
	{
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x00013E0C File Offset: 0x0001200C
		internal override byte CallId
		{
			get
			{
				return 40;
			}
		}
	}
}
