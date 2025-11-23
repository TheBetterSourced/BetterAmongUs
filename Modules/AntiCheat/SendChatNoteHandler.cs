using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000085 RID: 133
	[RegisterRPCHandler]
	internal sealed class SendChatNoteHandler : RPCHandler
	{
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0001387C File Offset: 0x00011A7C
		internal override byte CallId
		{
			get
			{
				return 16;
			}
		}
	}
}
