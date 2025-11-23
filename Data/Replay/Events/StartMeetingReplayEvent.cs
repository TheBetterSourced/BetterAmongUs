using System;
using System.Runtime.CompilerServices;

namespace BetterAmongUs.Data.Replay.Events
{
	// Token: 0x020000D9 RID: 217
	internal class StartMeetingReplayEvent : IReplayEvent<ValueTuple<int, int>>, IReplayEvent
	{
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x0001E048 File Offset: 0x0001C248
		
		public string Id
		{
			
			get
			{
				return "start_meeting";
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x0001E05F File Offset: 0x0001C25F
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x0001E067 File Offset: 0x0001C267
		public ValueTuple<int, int> EventData { get; set; }

		// Token: 0x060004FC RID: 1276 RVA: 0x0001E070 File Offset: 0x0001C270
		public void Play()
		{
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x0001E073 File Offset: 0x0001C273
		
		public void Record(PlayerControl player, PlayerControl target)
		{
			this.EventData = new ValueTuple<int, int>((int)player.PlayerId, (target != null) ? ((int)target.PlayerId) : -1);
		}
	}
}
