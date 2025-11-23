using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Items.Attributes;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000087 RID: 135
	[RegisterRPCHandler]
	internal sealed class SetColorHandler : RPCHandler
	{
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x000139AC File Offset: 0x00011BAC
		internal override byte CallId
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x000139BF File Offset: 0x00011BBF
		
		internal override void Handle(PlayerControl sender, MessageReader reader)
		{
		}
	}
}
