using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Items.Attributes;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200006B RID: 107
	[RegisterRPCHandler]
	internal sealed class CheckSporeHandler : RPCHandler
	{
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600024A RID: 586 RVA: 0x00012160 File Offset: 0x00010360
		internal override byte CallId
		{
			get
			{
				return 54;
			}
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00012174 File Offset: 0x00010374
		
		internal override bool HandleAntiCheatCancel(PlayerControl sender, MessageReader reader)
		{
			return GameState.IsHost;
		}
	}
}
