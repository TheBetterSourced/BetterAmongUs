using System;
using System.Runtime.CompilerServices;
using AmongUs.GameOptions;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Managers;
using Hazel;
using InnerNet;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000099 RID: 153
	[RegisterRPCHandler]
	internal sealed class ShapeshiftHandler : RPCHandler
	{
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060002CE RID: 718 RVA: 0x00013EAC File Offset: 0x000120AC
		internal override byte CallId
		{
			get
			{
				return 46;
			}
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00013EC0 File Offset: 0x000120C0
		
		internal override bool HandleAntiCheatCancel(PlayerControl sender, MessageReader reader)
		{
			MessageExtensions.ReadNetObject<PlayerControl>(reader);
			bool flag = reader.ReadBoolean();
			bool flag2 = !sender.Is((RoleTypes)5) || !sender.IsAlive();
			bool result;
			if (flag2)
			{
				bool flag3 = BetterNotificationManager.NotifyCheat(sender, base.GetFormatActionText(), "", true, false);
				if (flag3)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 2);
					defaultInterpolatedStringHandler.AppendFormatted<bool>(!sender.Is((RoleTypes)5));
					defaultInterpolatedStringHandler.AppendLiteral(" || ");
					defaultInterpolatedStringHandler.AppendFormatted<bool>(!sender.IsAlive());
					base.LogRpcInfo(defaultInterpolatedStringHandler.ToStringAndClear(), null);
				}
				result = false;
			}
			else
			{
				bool flag4 = !flag && !GameState.IsMeeting && !GameState.IsExilling && !sender.IsInVent();
				if (flag4)
				{
					bool flag5 = BetterNotificationManager.NotifyCheat(sender, base.GetFormatActionText(), "", true, false);
					if (flag5)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(12, 4);
						defaultInterpolatedStringHandler2.AppendFormatted<bool>(!flag);
						defaultInterpolatedStringHandler2.AppendLiteral(" && ");
						defaultInterpolatedStringHandler2.AppendFormatted<bool>(!GameState.IsMeeting);
						defaultInterpolatedStringHandler2.AppendLiteral(" && ");
						defaultInterpolatedStringHandler2.AppendFormatted<bool>(!GameState.IsExilling);
						defaultInterpolatedStringHandler2.AppendLiteral(" && ");
						defaultInterpolatedStringHandler2.AppendFormatted<bool>(!sender.IsInVent());
						base.LogRpcInfo(defaultInterpolatedStringHandler2.ToStringAndClear(), null);
					}
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}
	}
}
