using System;
using System.Runtime.CompilerServices;
using AmongUs.GameOptions;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200006C RID: 108
	
	
	[RegisterRPCHandler]
	internal sealed class CheckVanishHandler : RPCHandler
	{
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600024D RID: 589 RVA: 0x00012194 File Offset: 0x00010394
		internal override byte CallId
		{
			get
			{
				return 62;
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x000121A8 File Offset: 0x000103A8
		internal override bool BetterHandle(PlayerControl player, MessageReader reader)
		{
			bool flag = player.Is((RoleTypes)9) && player.IsAlive() && player.IsImpostorTeam() && !player.IsInVent() && !player.inMovingPlat && !player.onLadder && !player.MyPhysics.Animations.IsPlayingAnyLadderAnimation();
			if (flag)
			{
				bool amClient = AmongUsClient.Instance.AmClient;
				if (amClient)
				{
					player.SetRoleInvisibility(true, true, true);
				}
				player.RpcVanish();
			}
			return false;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0001222C File Offset: 0x0001042C
		internal override bool HandleAntiCheatCancel(PlayerControl sender, MessageReader reader)
		{
			return GameState.IsHost;
		}
	}
}
