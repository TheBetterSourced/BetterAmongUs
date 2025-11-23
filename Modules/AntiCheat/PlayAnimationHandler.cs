using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200007F RID: 127
	[RegisterRPCHandler]
	internal sealed class PlayAnimationHandler : RPCHandler
	{
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600027F RID: 639 RVA: 0x00012D74 File Offset: 0x00010F74
		internal override byte CallId
		{
			get
			{
				return 0;
			}
		}
	}
}
