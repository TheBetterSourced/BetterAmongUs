using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Items.Attributes;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000092 RID: 146
	[RegisterRPCHandler]
	internal sealed class SetScannerHandler : RPCHandler
	{
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060002BF RID: 703 RVA: 0x00013DCC File Offset: 0x00011FCC
		internal override byte CallId
		{
			get
			{
				return 15;
			}
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x00013DE0 File Offset: 0x00011FE0
		
		internal override void HandleAntiCheat(PlayerControl sender, MessageReader reader)
		{
		}
	}
}
