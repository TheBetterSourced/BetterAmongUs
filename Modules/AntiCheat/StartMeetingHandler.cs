using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200009D RID: 157
	[RegisterRPCHandler]
	internal sealed class StartMeetingHandler : RPCHandler
	{
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x000142B4 File Offset: 0x000124B4
		internal override byte CallId
		{
			get
			{
				return 14;
			}
		}
	}
}
