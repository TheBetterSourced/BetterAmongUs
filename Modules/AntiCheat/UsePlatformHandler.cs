using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x020000A2 RID: 162
	[RegisterRPCHandler]
	internal sealed class UsePlatformHandler : RPCHandler
	{
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x00014988 File Offset: 0x00012B88
		internal override byte CallId
		{
			get
			{
				return 32;
			}
		}
	}
}
