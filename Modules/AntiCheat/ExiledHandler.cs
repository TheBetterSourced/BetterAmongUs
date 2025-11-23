using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000076 RID: 118
	[RegisterRPCHandler]
	internal sealed class ExiledHandler : RPCHandler
	{
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000269 RID: 617 RVA: 0x0001277C File Offset: 0x0001097C
		internal override byte CallId
		{
			get
			{
				return 4;
			}
		}
	}
}
