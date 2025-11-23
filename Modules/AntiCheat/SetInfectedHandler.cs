using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200008A RID: 138
	[RegisterRPCHandler]
	internal sealed class SetInfectedHandler : RPCHandler
	{
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002AC RID: 684 RVA: 0x00013A0C File Offset: 0x00011C0C
		internal override byte CallId
		{
			get
			{
				return 3;
			}
		}
	}
}
