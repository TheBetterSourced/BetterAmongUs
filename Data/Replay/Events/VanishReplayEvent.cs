using System;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using AmongUs.GameOptions;
using BetterAmongUs.Helpers;

namespace BetterAmongUs.Data.Replay.Events
{
	// Token: 0x020000DB RID: 219
	[Serializable]
	internal class VanishReplayEvent : IReplayEvent<int>, IReplayEvent
	{
		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x0001E14C File Offset: 0x0001C34C
		
		public string Id
		{
			
			get
			{
				return "player_vanish";
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x0001E163 File Offset: 0x0001C363
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x0001E16B File Offset: 0x0001C36B
		[JsonInclude]
		public int EventData { get; set; }

		// Token: 0x06000508 RID: 1288 RVA: 0x0001E174 File Offset: 0x0001C374
		public void Play()
		{
			PlayerControl playerControl = Utils.PlayerFromPlayerId(this.EventData);
			RoleTypes? roleTypes = (playerControl != null) ? new RoleTypes?(playerControl.Data.RoleType) : null;
			RoleTypes roleTypes2 = (RoleTypes)9;
			bool flag = (roleTypes.GetValueOrDefault() == roleTypes2 & roleTypes != null) && playerControl != null;
			if (flag)
			{
				playerControl.SetRoleInvisibility(true, true, true);
			}
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0001E1E5 File Offset: 0x0001C3E5
		
		public void Record(PlayerControl player)
		{
			this.EventData = (int)player.PlayerId;
		}
	}
}
