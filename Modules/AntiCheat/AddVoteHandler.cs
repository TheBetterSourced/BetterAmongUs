using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200005E RID: 94
	[RegisterRPCHandler]
	internal sealed class AddVoteHandler : RPCHandler
	{
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600021C RID: 540 RVA: 0x00010C60 File Offset: 0x0000EE60
		internal override byte CallId
		{
			get
			{
				return 26;
			}
		}
	}
}
