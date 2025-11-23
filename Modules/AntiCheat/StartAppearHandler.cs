using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Managers;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200009C RID: 156
	[RegisterRPCHandler]
	internal sealed class StartAppearHandler : RPCHandler
	{
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x00014188 File Offset: 0x00012388
		internal override byte CallId
		{
			get
			{
				return 65;
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0001419C File Offset: 0x0001239C
		
		internal override bool HandleAntiCheatCancel(PlayerControl sender, MessageReader reader)
		{
			bool flag = reader.ReadBoolean();
			bool flag2 = !StaticInstanceAttribute<RPCHandler>.GetClassInstance<StartVanishHandler>().RoleCheck(sender);
			bool result;
			if (flag2)
			{
				result = false;
			}
			else
			{
				bool flag3 = !flag && !sender.IsInVent() && !GameState.IsMeeting && !GameState.IsExilling;
				if (flag3)
				{
					bool flag4 = BetterNotificationManager.NotifyCheat(sender, base.GetFormatActionText(), "", true, false);
					if (flag4)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 4);
						defaultInterpolatedStringHandler.AppendFormatted<bool>(!flag);
						defaultInterpolatedStringHandler.AppendLiteral(" && (");
						defaultInterpolatedStringHandler.AppendFormatted<bool>(!sender.IsInVent());
						defaultInterpolatedStringHandler.AppendLiteral(" && ");
						defaultInterpolatedStringHandler.AppendFormatted<bool>(!GameState.IsMeeting);
						defaultInterpolatedStringHandler.AppendLiteral(" && ");
						defaultInterpolatedStringHandler.AppendFormatted<bool>(!GameState.IsExilling);
						defaultInterpolatedStringHandler.AppendLiteral(")");
						base.LogRpcInfo(defaultInterpolatedStringHandler.ToStringAndClear(), null);
						sender.HandleServerAppear(true);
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
