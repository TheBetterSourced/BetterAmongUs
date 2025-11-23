using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x020000A4 RID: 164
	[RegisterRPCHandler]
	internal sealed class VotingCompleteHandler : RPCHandler
	{
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x000149C8 File Offset: 0x00012BC8
		internal override byte CallId
		{
			get
			{
				return 23;
			}
		}
	}
}
