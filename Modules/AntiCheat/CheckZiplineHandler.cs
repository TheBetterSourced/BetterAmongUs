using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Items.Attributes;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200006D RID: 109
	[RegisterRPCHandler]
	internal sealed class CheckZiplineHandler : RPCHandler
	{
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000251 RID: 593 RVA: 0x0001224C File Offset: 0x0001044C
		internal override byte CallId
		{
			get
			{
				return 51;
			}
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00012260 File Offset: 0x00010460
		
		internal override bool HandleAntiCheatCancel(PlayerControl sender, MessageReader reader)
		{
			return GameState.IsHost;
		}
	}
}
