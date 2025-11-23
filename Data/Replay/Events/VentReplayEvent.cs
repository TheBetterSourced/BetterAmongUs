using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using BetterAmongUs.Helpers;

namespace BetterAmongUs.Data.Replay.Events
{
	// Token: 0x020000DC RID: 220
	[Serializable]
	internal class VentReplayEvent : IReplayEvent<ValueTuple<int, bool, int>>, IReplayEvent
	{
		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x0001E200 File Offset: 0x0001C400
		
		public string Id
		{
			
			get
			{
				return "player_vent";
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x0001E217 File Offset: 0x0001C417
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x0001E21F File Offset: 0x0001C41F
		[JsonInclude]
		public ValueTuple<int, bool, int> EventData { get; set; }

		// Token: 0x0600050E RID: 1294 RVA: 0x0001E228 File Offset: 0x0001C428
		public void Play()
		{
			Vent vent = ShipStatus.Instance.AllVents.First((Vent v) => v.Id == this.EventData.Item3);
			PlayerControl playerControl = Utils.PlayerFromPlayerId(this.EventData.Item1);
			bool flag = vent != null && playerControl != null;
			if (flag)
			{
				bool item = this.EventData.Item2;
				if (item)
				{
					vent.ExitVent(playerControl);
				}
				else
				{
					vent.EnterVent(playerControl);
				}
			}
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0001E29E File Offset: 0x0001C49E
		
		public void Record(PlayerControl player, bool exit, int ventId)
		{
			this.EventData = new ValueTuple<int, bool, int>((int)player.PlayerId, exit, ventId);
		}
	}
}
