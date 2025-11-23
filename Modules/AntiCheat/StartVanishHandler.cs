using System;
using System.Runtime.CompilerServices;
using AmongUs.GameOptions;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Managers;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200009E RID: 158
	
	
	[RegisterRPCHandler]
	internal sealed class StartVanishHandler : RPCHandler
	{
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060002DB RID: 731 RVA: 0x000142D4 File Offset: 0x000124D4
		internal override byte CallId
		{
			get
			{
				return 63;
			}
		}

		// Token: 0x060002DC RID: 732 RVA: 0x000142E8 File Offset: 0x000124E8
		internal override bool HandleAntiCheatCancel(PlayerControl sender, MessageReader reader)
		{
			bool flag = !this.RoleCheck(sender);
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = sender.IsInVent() && BetterNotificationManager.NotifyCheat(sender, base.GetFormatActionText(), "", true, false);
				if (flag2)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 1);
					defaultInterpolatedStringHandler.AppendFormatted<bool>(sender.IsInVent());
					base.LogRpcInfo(defaultInterpolatedStringHandler.ToStringAndClear(), null);
				}
				result = true;
			}
			return result;
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00014358 File Offset: 0x00012558
		internal bool RoleCheck(PlayerControl sender)
		{
			bool flag = !sender.Is((RoleTypes)9) || !sender.IsAlive();
			bool result;
			if (flag)
			{
				bool flag2 = BetterNotificationManager.NotifyCheat(sender, base.GetFormatActionText(), "", true, false);
				if (flag2)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 2);
					defaultInterpolatedStringHandler.AppendFormatted<bool>(!sender.Is((RoleTypes)9));
					defaultInterpolatedStringHandler.AppendLiteral(" || ");
					defaultInterpolatedStringHandler.AppendFormatted<bool>(!sender.IsAlive());
					base.LogRpcInfo(defaultInterpolatedStringHandler.ToStringAndClear(), null);
				}
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}
	}
}
