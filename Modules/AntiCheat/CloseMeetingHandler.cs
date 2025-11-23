using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000071 RID: 113
	[RegisterRPCHandler]
	internal sealed class CloseMeetingHandler : RPCHandler
	{
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600025B RID: 603 RVA: 0x00012338 File Offset: 0x00010538
		internal override byte CallId
		{
			get
			{
				return 22;
			}
		}
	}
}
