using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Items.Attributes;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000066 RID: 102
	[RegisterRPCHandler]
	internal sealed class CheckColorHandler : RPCHandler
	{
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000238 RID: 568 RVA: 0x00011D18 File Offset: 0x0000FF18
		internal override byte CallId
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00011D2C File Offset: 0x0000FF2C
		
		internal override bool HandleAntiCheatCancel(PlayerControl sender, MessageReader reader)
		{
			return GameState.IsHost;
		}
	}
}
