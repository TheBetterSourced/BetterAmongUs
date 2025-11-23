using System;
using System.Runtime.CompilerServices;
using Hazel;
using InnerNet;

namespace BetterAmongUs.Items.Structs
{
	// Token: 0x020000AB RID: 171
	
	
	internal struct RPCData
	{
		// Token: 0x0600032B RID: 811 RVA: 0x00015C8C File Offset: 0x00013E8C
		public RPCData(InnerNetObject sender, SendOption sendOption, int targetId, RpcCalls callId, MessageReader reader)
		{
			this.Sender = sender;
			this.SendOption = sendOption;
			this.TargetId = targetId;
			this.CalledRpc = callId;
			this.Reader = reader;
		}

		// Token: 0x0400011A RID: 282
		public readonly InnerNetObject Sender;

		// Token: 0x0400011B RID: 283
		public readonly SendOption SendOption;

		// Token: 0x0400011C RID: 284
		public readonly int TargetId;

		// Token: 0x0400011D RID: 285
		public readonly RpcCalls CalledRpc;

		// Token: 0x0400011E RID: 286
		public readonly MessageReader Reader;
	}
}
