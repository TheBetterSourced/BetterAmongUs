using System;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using AmongUs.GameOptions;
using BetterAmongUs.Helpers;

namespace BetterAmongUs.Data.Replay.Events
{
	// Token: 0x020000D8 RID: 216
	[Serializable]
	internal class ShapeshiftReplayEvent : IReplayEvent<ValueTuple<int, int, bool>>, IReplayEvent
	{
		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x0001DF68 File Offset: 0x0001C168
		
		public string Id
		{
			
			get
			{
				return "player_shapeshift";
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x0001DF7F File Offset: 0x0001C17F
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x0001DF87 File Offset: 0x0001C187
		[JsonInclude]
		public ValueTuple<int, int, bool> EventData { get; set; }

		// Token: 0x060004F6 RID: 1270 RVA: 0x0001DF90 File Offset: 0x0001C190
		public void Play()
		{
			PlayerControl playerControl = Utils.PlayerFromPlayerId(this.EventData.Item1);
			PlayerControl playerControl2 = Utils.PlayerFromPlayerId(this.EventData.Item2);
			RoleTypes? roleTypes = (playerControl != null) ? new RoleTypes?(playerControl.Data.RoleType) : null;
			RoleTypes roleTypes2 = (RoleTypes)5;
			bool flag = (roleTypes.GetValueOrDefault() == roleTypes2 & roleTypes != null) && playerControl != null;
			if (flag)
			{
				playerControl.Shapeshift(playerControl2, this.EventData.Item3);
			}
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0001E021 File Offset: 0x0001C221
		
		public void Record(PlayerControl killer, PlayerControl target, bool animate)
		{
			this.EventData = new ValueTuple<int, int, bool>((int)killer.PlayerId, (int)target.PlayerId, animate);
		}
	}
}
