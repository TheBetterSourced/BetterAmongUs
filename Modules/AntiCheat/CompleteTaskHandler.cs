using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Managers;
using BetterAmongUs.Mono;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000072 RID: 114
	[RegisterRPCHandler]
	internal sealed class CompleteTaskHandler : RPCHandler
	{
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600025D RID: 605 RVA: 0x00012358 File Offset: 0x00010558
		internal override byte CallId
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0001236C File Offset: 0x0001056C
		
		internal override void HandleAntiCheat(PlayerControl sender, MessageReader reader)
		{
			uint taskId = reader.ReadPackedUInt32();
			bool flag = (sender.IsImpostorTeam() || !sender.Data.Tasks.AnyIl2Cpp((NetworkedPlayerInfo.TaskInfo task) => task.Id == taskId) || sender.BetterData().AntiCheatInfo.LastTaskId == taskId || (sender.BetterData().AntiCheatInfo.LastTaskId != taskId && sender.BetterData().AntiCheatInfo.TimeSinceLastTask < 1.25f)) && BetterNotificationManager.NotifyCheat(sender, base.GetFormatActionText(), "", true, false);
			if (flag)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 5);
				defaultInterpolatedStringHandler.AppendFormatted<bool>(sender.IsImpostorTeam());
				defaultInterpolatedStringHandler.AppendLiteral(" || ");
				defaultInterpolatedStringHandler.AppendFormatted<bool>(!sender.Data.Tasks.AnyIl2Cpp((NetworkedPlayerInfo.TaskInfo task) => task.Id == taskId));
				defaultInterpolatedStringHandler.AppendLiteral(" ||");
				defaultInterpolatedStringHandler.AppendLiteral(" ");
				defaultInterpolatedStringHandler.AppendFormatted<bool>(sender.BetterData().AntiCheatInfo.LastTaskId == taskId);
				defaultInterpolatedStringHandler.AppendLiteral(" || (");
				defaultInterpolatedStringHandler.AppendFormatted<bool>(sender.BetterData().AntiCheatInfo.LastTaskId != taskId);
				defaultInterpolatedStringHandler.AppendLiteral(" && ");
				defaultInterpolatedStringHandler.AppendFormatted<bool>(sender.BetterData().AntiCheatInfo.TimeSinceLastTask < 1.25f);
				defaultInterpolatedStringHandler.AppendLiteral(")");
				base.LogRpcInfo(defaultInterpolatedStringHandler.ToStringAndClear(), null);
			}
			sender.BetterData().AntiCheatInfo.TimeSinceLastTask = 0f;
			sender.BetterData().AntiCheatInfo.LastTaskId = taskId;
		}
	}
}
