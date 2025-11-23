using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Items.Attributes;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000077 RID: 119
	[RegisterRPCHandler]
	internal sealed class ExitVentHandler : RPCHandler
	{
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600026B RID: 619 RVA: 0x00012798 File Offset: 0x00010998
		internal override byte CallId
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x0600026C RID: 620 RVA: 0x000127AC File Offset: 0x000109AC
		
		internal override void HandleAntiCheat(PlayerControl sender, MessageReader reader)
		{
			StaticInstanceAttribute<RPCHandler>.GetClassInstance<EnterVentHandler>().HandleAntiCheat(sender, reader);
		}
	}
}
