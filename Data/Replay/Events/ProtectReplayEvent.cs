using System;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using AmongUs.GameOptions;
using BetterAmongUs.Helpers;

namespace BetterAmongUs.Data.Replay.Events
{
	// Token: 0x020000D7 RID: 215
	[Serializable]
	internal class ProtectReplayEvent : IReplayEvent<ValueTuple<int, int>>, IReplayEvent
	{
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x0001DE84 File Offset: 0x0001C084
		
		public string Id
		{
			
			get
			{
				return "protect_player";
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x0001DE9B File Offset: 0x0001C09B
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x0001DEA3 File Offset: 0x0001C0A3
		[JsonInclude]
		public ValueTuple<int, int> EventData { get; set; }

		// Token: 0x060004F0 RID: 1264 RVA: 0x0001DEAC File Offset: 0x0001C0AC
		public void Play()
		{
			PlayerControl playerControl = Utils.PlayerFromPlayerId(this.EventData.Item1);
			PlayerControl playerControl2 = Utils.PlayerFromPlayerId(this.EventData.Item2);
			RoleTypes? roleTypes = (playerControl != null) ? new RoleTypes?(playerControl.Data.RoleType) : null;
			RoleTypes roleTypes2 = (RoleTypes)4;
			bool flag = (roleTypes.GetValueOrDefault() == roleTypes2 & roleTypes != null) && playerControl != null;
			if (flag)
			{
				playerControl.ProtectPlayer(playerControl2, playerControl.Data.DefaultOutfit.ColorId);
			}
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0001DF42 File Offset: 0x0001C142
		
		public void Record(PlayerControl player, PlayerControl target)
		{
			this.EventData = new ValueTuple<int, int>((int)player.PlayerId, (int)target.PlayerId);
		}
	}
}
