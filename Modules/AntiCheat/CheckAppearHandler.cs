using System;
using System.Runtime.CompilerServices;
using AmongUs.GameOptions;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000065 RID: 101
	
	
	[RegisterRPCHandler]
	internal sealed class CheckAppearHandler : RPCHandler
	{
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000234 RID: 564 RVA: 0x00011C38 File Offset: 0x0000FE38
		internal override byte CallId
		{
			get
			{
				return 64;
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00011C4C File Offset: 0x0000FE4C
		internal override bool BetterHandle(PlayerControl sender, MessageReader reader)
		{
			bool flag = reader.ReadBoolean();
			bool flag2 = sender.Is((RoleTypes)9) && sender.IsAlive() && sender.IsImpostorTeam() && !sender.inMovingPlat && !sender.onLadder && !sender.MyPhysics.Animations.IsPlayingAnyLadderAnimation();
			if (flag2)
			{
				bool flag3 = !sender.IsInVent() && !flag;
				if (flag3)
				{
					return false;
				}
				bool amClient = AmongUsClient.Instance.AmClient;
				if (amClient)
				{
					sender.SetRoleInvisibility(false, !sender.IsInVent(), true);
				}
				sender.RpcAppear(!sender.IsInVent());
			}
			return false;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00011CF8 File Offset: 0x0000FEF8
		internal override bool HandleAntiCheatCancel(PlayerControl sender, MessageReader reader)
		{
			return GameState.IsHost;
		}
	}
}
