using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using Hazel;
using InnerNet;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000067 RID: 103
	
	
	[RegisterRPCHandler]
	internal sealed class CheckMurderHandler : RPCHandler
	{
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600023B RID: 571 RVA: 0x00011D4C File Offset: 0x0000FF4C
		internal override byte CallId
		{
			get
			{
				return 47;
			}
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00011D60 File Offset: 0x0000FF60
		internal override bool BetterHandle(PlayerControl sender, MessageReader reader)
		{
			PlayerControl playerControl = MessageExtensions.ReadNetObject<PlayerControl>(reader);
			bool flag = playerControl != null && sender.IsAlive() && sender.IsImpostorTeam() && !sender.inMovingPlat && !sender.IsInVent() && !sender.IsInVanish() && !sender.shapeshifting && !sender.onLadder && !sender.MyPhysics.Animations.IsPlayingAnyLadderAnimation() && RPCHandler.CheckRange(sender.GetCustomPosition(), playerControl.GetCustomPosition(), 3f) && playerControl.IsAlive() && !playerControl.IsImpostorTeam() && !playerControl.inMovingPlat && !playerControl.IsInVent() && !playerControl.onLadder && !playerControl.MyPhysics.Animations.IsPlayingAnyLadderAnimation();
			if (flag)
			{
				sender.RpcMurderPlayer(playerControl, true);
			}
			return false;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00011E40 File Offset: 0x00010040
		internal override bool HandleAntiCheatCancel(PlayerControl sender, MessageReader reader)
		{
			return GameState.IsHost;
		}
	}
}
