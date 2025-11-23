using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Managers;
using Hazel;
using InnerNet;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000074 RID: 116
	internal class DespawnNetObjectHandler : RPCHandler
	{
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000263 RID: 611 RVA: 0x00012678 File Offset: 0x00010878
		internal override byte GameDataTag
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0001268C File Offset: 0x0001088C
		
		internal override void HandleGameData(MessageReader reader)
		{
			uint num = reader.ReadPackedUInt32();
			PlayerControl playerControl = base.innerNetClient.FindObjectByNetId<InnerNetObject>(num) as PlayerControl;
			bool flag = playerControl != null;
			if (flag)
			{
				BetterNotificationManager.NotifyCheat(playerControl, "Attempting to despawn player", "", true, true);
			}
		}
	}
}
