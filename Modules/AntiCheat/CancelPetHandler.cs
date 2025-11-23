using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000063 RID: 99
	[RegisterRPCHandler]
	internal sealed class CancelPetHandler : RPCHandler
	{
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000230 RID: 560 RVA: 0x00011BF8 File Offset: 0x0000FDF8
		internal override byte CallId
		{
			get
			{
				return 50;
			}
		}
	}
}
