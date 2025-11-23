using System;
using System.Runtime.CompilerServices;
using AmongUs.GameOptions;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using Hazel;
using InnerNet;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000069 RID: 105
	
	
	[RegisterRPCHandler]
	internal sealed class CheckProtectHandler : RPCHandler
	{
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000242 RID: 578 RVA: 0x00011FB8 File Offset: 0x000101B8
		internal override byte CallId
		{
			get
			{
				return 48;
			}
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00011FCC File Offset: 0x000101CC
		internal override bool BetterHandle(PlayerControl sender, MessageReader reader)
		{
			PlayerControl playerControl = MessageExtensions.ReadNetObject<PlayerControl>(reader);
			bool flag = playerControl != null && sender.Is((RoleTypes)4) && !sender.IsAlive() && !sender.IsImpostorTeam() && RPCHandler.CheckRange(sender.GetCustomPosition(), playerControl.GetCustomPosition(), 3f) && playerControl.IsAlive();
			if (flag)
			{
				sender.RpcProtectPlayer(playerControl, sender.Data.DefaultOutfit.ColorId);
			}
			return false;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00012048 File Offset: 0x00010248
		internal override bool HandleAntiCheatCancel(PlayerControl sender, MessageReader reader)
		{
			return GameState.IsHost;
		}
	}
}
