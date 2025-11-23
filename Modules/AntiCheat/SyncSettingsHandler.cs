using System;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200009F RID: 159
	[RegisterRPCHandler]
	internal sealed class SyncSettingsHandler : RPCHandler
	{
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060002DF RID: 735 RVA: 0x000143F8 File Offset: 0x000125F8
		internal override byte CallId
		{
			get
			{
				return 2;
			}
		}
	}
}
