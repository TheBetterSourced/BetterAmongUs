using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200006E RID: 110
	[RegisterRPCHandler]
	internal sealed class ClearVoteHandler : RPCHandler
	{
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000254 RID: 596 RVA: 0x00012280 File Offset: 0x00010480
		internal override byte CallId
		{
			get
			{
				return 25;
			}
		}
	}
}
