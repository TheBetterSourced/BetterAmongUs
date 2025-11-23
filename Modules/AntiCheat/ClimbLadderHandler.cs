using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200006F RID: 111
	[RegisterRPCHandler]
	internal sealed class ClimbLadderHandler : RPCHandler
	{
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000256 RID: 598 RVA: 0x000122A0 File Offset: 0x000104A0
		internal override byte CallId
		{
			get
			{
				return 31;
			}
		}
	}
}
