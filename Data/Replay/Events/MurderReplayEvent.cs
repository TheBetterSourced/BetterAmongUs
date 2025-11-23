using System;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using BetterAmongUs.Helpers;

namespace BetterAmongUs.Data.Replay.Events
{
	// Token: 0x020000D5 RID: 213
	[Serializable]
	internal class MurderReplayEvent : IReplayEvent<ValueTuple<int, int>>, IReplayEvent
	{
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x0001DD44 File Offset: 0x0001BF44
		
		public string Id
		{
			
			get
			{
				return "player_murder";
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x0001DD5B File Offset: 0x0001BF5B
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x0001DD63 File Offset: 0x0001BF63
		[JsonInclude]
		public ValueTuple<int, int> EventData { get; set; }

		// Token: 0x060004E4 RID: 1252 RVA: 0x0001DD6C File Offset: 0x0001BF6C
		public void Play()
		{
			PlayerControl playerControl = Utils.PlayerFromPlayerId(this.EventData.Item1);
			PlayerControl playerControl2 = Utils.PlayerFromPlayerId(this.EventData.Item2);
			bool flag = playerControl == null;
			if (!flag)
			{
				playerControl.MurderPlayer(playerControl2, (MurderResultFlags)1);
			}
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0001DDB3 File Offset: 0x0001BFB3
		
		public void Record(PlayerControl killer, PlayerControl target)
		{
			this.EventData = new ValueTuple<int, int>((int)killer.PlayerId, (int)target.PlayerId);
		}
	}
}
