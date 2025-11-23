using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Text;
using AmongUs.GameOptions;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Enums;
using BetterAmongUs.Mono;
using UnityEngine;

namespace BetterAmongUs.Managers
{
	// Token: 0x020000A7 RID: 167
	
	
	internal static class HostManager
	{
		// Token: 0x06000304 RID: 772 RVA: 0x000151C5 File Offset: 0x000133C5
		internal static void SyncNames(NameSyncType syncType, float sDelay, int repeat = 1)
		{
		}

		// Token: 0x06000305 RID: 773 RVA: 0x000151C8 File Offset: 0x000133C8
		private static IEnumerator CoSyncNamesDelay(NameSyncType syncType, float sDelay, int repeat)
		{
			yield break;
		}

		// Token: 0x06000306 RID: 774 RVA: 0x000151E5 File Offset: 0x000133E5
		internal static void SyncNames(NameSyncType syncType)
		{
		}

		// Token: 0x06000307 RID: 775 RVA: 0x000151E8 File Offset: 0x000133E8
		private static void SyncResetName(PlayerControl player)
		{
			player.RpcSetName(player.BetterData().RealName);
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00015200 File Offset: 0x00013400
		private static void SyncNamesForGameplay(NetworkedPlayerInfo playerData, PlayerControl target, StringBuilder sb, NetworkedPlayerInfo playerNonShapeshift, bool isMeeting)
		{
			bool flag = false;
			bool flag2 = (playerNonShapeshift.IsImpostorTeam() && target.IsImpostorTeam()) || playerNonShapeshift.PlayerId == target.Data.PlayerId || (!target.IsAlive() && !target.Is((RoleTypes)4));
			if (flag2)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
				defaultInterpolatedStringHandler.AppendLiteral("<color=");
				defaultInterpolatedStringHandler.AppendFormatted(playerNonShapeshift.GetTeamHexColor());
				defaultInterpolatedStringHandler.AppendLiteral(">");
				defaultInterpolatedStringHandler.AppendFormatted(playerNonShapeshift.RoleType.GetRoleName());
				defaultInterpolatedStringHandler.AppendLiteral("</color>");
				string text = defaultInterpolatedStringHandler.ToStringAndClear();
				bool flag3 = !playerNonShapeshift.IsImpostorTeam() && playerNonShapeshift.Tasks.Count > 0;
				if (flag3)
				{
					int value = playerNonShapeshift.Tasks.CountIl2Cpp((NetworkedPlayerInfo.TaskInfo task) => task.Complete);
					string str = text;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 2);
					defaultInterpolatedStringHandler.AppendLiteral(" <color=#cbcbcb>(");
					defaultInterpolatedStringHandler.AppendFormatted<int>(value);
					defaultInterpolatedStringHandler.AppendLiteral("/");
					defaultInterpolatedStringHandler.AppendFormatted<int>(playerNonShapeshift.Tasks.Count);
					defaultInterpolatedStringHandler.AppendLiteral(")</color>");
					text = str + defaultInterpolatedStringHandler.ToStringAndClear();
				}
				sb.Append(text.Size(60f));
				flag = true;
			}
			bool flag4 = flag;
			if (flag4)
			{
				sb.Append('\n');
			}
			StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(0, 1, sb);
			appendInterpolatedStringHandler.AppendFormatted(playerData.BetterData().RealName);
			sb.Append(ref appendInterpolatedStringHandler);
			bool flag5 = flag && !isMeeting;
			if (flag5)
			{
				sb.Append("\n ");
			}
		}

		// Token: 0x06000309 RID: 777 RVA: 0x000153CD File Offset: 0x000135CD
		internal static void SetCustomEjectMessage(string msg)
		{
		}

		// Token: 0x04000110 RID: 272
		private static Coroutine syncCoroutine;
	}
}
