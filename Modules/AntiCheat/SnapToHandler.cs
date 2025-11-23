using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200009B RID: 155
	[RegisterRPCHandler]
	internal sealed class SnapToHandler : RPCHandler
	{
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x00014168 File Offset: 0x00012368
		internal override byte CallId
		{
			get
			{
				return 21;
			}
		}
	}
}
