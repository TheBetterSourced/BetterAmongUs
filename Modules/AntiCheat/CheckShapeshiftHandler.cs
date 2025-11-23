using System;
using System.Runtime.CompilerServices;
using AmongUs.GameOptions;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using Hazel;
using InnerNet;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200006A RID: 106
	
	
	[RegisterRPCHandler]
	internal sealed class CheckShapeshiftHandler : RPCHandler
	{
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000246 RID: 582 RVA: 0x00012068 File Offset: 0x00010268
		internal override byte CallId
		{
			get
			{
				return 55;
			}
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0001207C File Offset: 0x0001027C
		internal override bool BetterHandle(PlayerControl sender, MessageReader reader)
		{
			PlayerControl playerControl = MessageExtensions.ReadNetObject<PlayerControl>(reader);
			bool flag = reader.ReadBoolean();
			bool flag2 = playerControl != null && sender.Is((RoleTypes)5) && sender.IsAlive() && sender.IsImpostorTeam() && !sender.inMovingPlat && !sender.shapeshifting && !sender.onLadder && !sender.MyPhysics.Animations.IsPlayingAnyLadderAnimation();
			if (flag2)
			{
				bool flag3 = !sender.IsInVent() && !GameState.IsMeeting && !GameState.IsExilling && !flag;
				if (flag3)
				{
					return false;
				}
				sender.RpcShapeshift(playerControl, !sender.IsInVent() && !GameState.IsMeeting && !GameState.IsExilling);
			}
			return false;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00012140 File Offset: 0x00010340
		internal override bool HandleAntiCheatCancel(PlayerControl sender, MessageReader reader)
		{
			return GameState.IsHost;
		}
	}
}
