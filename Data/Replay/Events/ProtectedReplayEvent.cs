using System;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using BetterAmongUs.Helpers;
using UnityEngine;

namespace BetterAmongUs.Data.Replay.Events
{
	// Token: 0x020000D6 RID: 214
	[Serializable]
	internal class ProtectedReplayEvent : IReplayEvent<ValueTuple<int, int>>, IReplayEvent
	{
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x0001DDD8 File Offset: 0x0001BFD8
		
		public string Id
		{
			
			get
			{
				return "player_protected";
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x0001DDEF File Offset: 0x0001BFEF
		// (set) Token: 0x060004E9 RID: 1257 RVA: 0x0001DDF7 File Offset: 0x0001BFF7
		[JsonInclude]
		public ValueTuple<int, int> EventData { get; set; }

		// Token: 0x060004EA RID: 1258 RVA: 0x0001DE00 File Offset: 0x0001C000
		public void Play()
		{
			PlayerControl playerControl = Utils.PlayerFromPlayerId(this.EventData.Item2);
			RoleEffectAnimation roleEffectAnimation = UnityEngine.Object.Instantiate<RoleEffectAnimation>(DestroyableSingleton<RoleManager>.Instance.protectAnim, playerControl.transform);
			roleEffectAnimation.SetMaskLayerBasedOnWhoShouldSee(true);
			roleEffectAnimation.Play(playerControl, null, playerControl.cosmetics.FlipX, (RoleEffectAnimation.SoundType)2, 0f, true, 0f);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0001DE5D File Offset: 0x0001C05D
		
		public void Record(PlayerControl killer, PlayerControl target)
		{
			this.EventData = new ValueTuple<int, int>((int)killer.PlayerId, (int)target.PlayerId);
		}
	}
}
