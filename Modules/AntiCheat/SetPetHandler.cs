using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200008F RID: 143
	[RegisterRPCHandler]
	internal sealed class SetPetHandler : RPCHandler
	{
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x00013D6C File Offset: 0x00011F6C
		internal override byte CallId
		{
			get
			{
				return 17;
			}
		}
	}
}
