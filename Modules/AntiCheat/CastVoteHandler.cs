using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000064 RID: 100
	[RegisterRPCHandler]
	internal sealed class CastVoteHandler : RPCHandler
	{
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000232 RID: 562 RVA: 0x00011C18 File Offset: 0x0000FE18
		internal override byte CallId
		{
			get
			{
				return 24;
			}
		}
	}
}
