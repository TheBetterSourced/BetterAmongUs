using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000093 RID: 147
	[RegisterRPCHandler]
	internal sealed class SetSkinHandler : RPCHandler
	{
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x00013DEC File Offset: 0x00011FEC
		internal override byte CallId
		{
			get
			{
				return 10;
			}
		}
	}
}
