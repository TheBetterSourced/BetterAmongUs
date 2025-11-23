using System;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using AmongUs.GameOptions;
using BetterAmongUs.Helpers;

namespace BetterAmongUs.Data.Replay.Events
{
	// Token: 0x020000D2 RID: 210
	[Serializable]
	internal class AppearReplayEvent : IReplayEvent<ValueTuple<int, bool>>, IReplayEvent
	{
		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x0001DC7C File Offset: 0x0001BE7C
		
		public string Id
		{
			
			get
			{
				return "player_appear";
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x0001DC93 File Offset: 0x0001BE93
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x0001DC9B File Offset: 0x0001BE9B
		[JsonInclude]
		public ValueTuple<int, bool> EventData { get; set; }

		// Token: 0x060004DA RID: 1242 RVA: 0x0001DCA4 File Offset: 0x0001BEA4
		public void Play()
		{
			PlayerControl playerControl = Utils.PlayerFromPlayerId(this.EventData.Item1);
			RoleTypes? roleTypes = (playerControl != null) ? new RoleTypes?(playerControl.Data.RoleType) : null;
			RoleTypes roleTypes2 = (RoleTypes)9;
			bool flag = (roleTypes.GetValueOrDefault() == roleTypes2 & roleTypes != null) && playerControl != null;
			if (flag)
			{
				playerControl.SetRoleInvisibility(false, this.EventData.Item2, true);
			}
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x0001DD24 File Offset: 0x0001BF24
		
		public void Record(PlayerControl player, bool animate)
		{
			this.EventData = new ValueTuple<int, bool>((int)player.PlayerId, animate);
		}
	}
}
