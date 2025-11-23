using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000088 RID: 136
	[RegisterRPCHandler]
	internal sealed class SetHatHandler : RPCHandler
	{
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x000139CC File Offset: 0x00011BCC
		internal override byte CallId
		{
			get
			{
				return 9;
			}
		}
	}
}
