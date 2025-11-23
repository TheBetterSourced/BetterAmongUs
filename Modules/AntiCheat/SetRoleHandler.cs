using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000091 RID: 145
	[RegisterRPCHandler]
	internal sealed class SetRoleHandler : RPCHandler
	{
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060002BD RID: 701 RVA: 0x00013DAC File Offset: 0x00011FAC
		internal override byte CallId
		{
			get
			{
				return 44;
			}
		}
	}
}
