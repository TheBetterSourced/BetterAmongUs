using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000090 RID: 144
	[RegisterRPCHandler]
	internal sealed class SetPetStrHandler : RPCHandler
	{
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060002BB RID: 699 RVA: 0x00013D8C File Offset: 0x00011F8C
		internal override byte CallId
		{
			get
			{
				return 41;
			}
		}
	}
}
