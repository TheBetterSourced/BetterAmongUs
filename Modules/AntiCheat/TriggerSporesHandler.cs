using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x020000A0 RID: 160
	[RegisterRPCHandler]
	internal sealed class TriggerSporesHandler : RPCHandler
	{
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x00014414 File Offset: 0x00012614
		internal override byte CallId
		{
			get
			{
				return 53;
			}
		}
	}
}
