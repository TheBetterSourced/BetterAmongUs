using System;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using BetterAmongUs.Helpers;

namespace BetterAmongUs.Data.Replay.Events
{
	// Token: 0x020000DA RID: 218
	[Serializable]
	internal class UpdateSystemReplayEvent : IReplayEvent<ValueTuple<byte, int, byte>>, IReplayEvent
	{
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x0001E0A4 File Offset: 0x0001C2A4
		
		public string Id
		{
			
			get
			{
				return "update_system";
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x0001E0BB File Offset: 0x0001C2BB
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x0001E0C3 File Offset: 0x0001C2C3
		[JsonInclude]
		public ValueTuple<byte, int, byte> EventData { get; set; }

		// Token: 0x06000502 RID: 1282 RVA: 0x0001E0CC File Offset: 0x0001C2CC
		public void Play()
		{
			PlayerControl playerControl = Utils.PlayerFromPlayerId(this.EventData.Item2);
			bool flag = playerControl != null;
			if (flag)
			{
				ShipStatus instance = ShipStatus.Instance;
				bool flag2 = instance == null;
				if (!flag2)
				{
					instance.UpdateSystem((SystemTypes)this.EventData.Item1, playerControl, this.EventData.Item3);
				}
			}
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0001E12A File Offset: 0x0001C32A
		
		public void Record(SystemTypes system, PlayerControl player, byte amount)
		{
			this.EventData = new ValueTuple<byte, int, byte>((byte)system, (int)player.PlayerId, amount);
		}
	}
}
