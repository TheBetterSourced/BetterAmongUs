using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000096 RID: 150
	[RegisterRPCHandler]
	internal sealed class SetTasksHandler : RPCHandler
	{
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x00013E4C File Offset: 0x0001204C
		internal override byte CallId
		{
			get
			{
				return 29;
			}
		}
	}
}
