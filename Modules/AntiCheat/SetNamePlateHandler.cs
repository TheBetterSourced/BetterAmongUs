using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200008D RID: 141
	[RegisterRPCHandler]
	internal sealed class SetNamePlateHandler : RPCHandler
	{
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x00013D2C File Offset: 0x00011F2C
		internal override byte CallId
		{
			get
			{
				return 37;
			}
		}
	}
}
