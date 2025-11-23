using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000062 RID: 98
	[RegisterRPCHandler]
	internal sealed class BootFromVentHandler : RPCHandler
	{
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600022E RID: 558 RVA: 0x00011BD8 File Offset: 0x0000FDD8
		internal override byte CallId
		{
			get
			{
				return 34;
			}
		}
	}
}
