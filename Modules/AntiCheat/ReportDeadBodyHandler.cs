using System;
using System.Linq;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Managers;
using BetterAmongUs.Patches.Gameplay.UI;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000082 RID: 130
	[RegisterRPCHandler]
	internal sealed class ReportDeadBodyHandler : RPCHandler
	{
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000286 RID: 646 RVA: 0x00012E2C File Offset: 0x0001102C
		internal override byte CallId
		{
			get
			{
				return 11;
			}
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00012E40 File Offset: 0x00011040
		
		internal override bool HandleAntiCheatCancel(PlayerControl sender, MessageReader reader)
		{
			bool isInGamePlay = GameState.IsInGamePlay;
			if (isInGamePlay)
			{
				bool flag = BAUPlugin.AllPlayerControls.All((PlayerControl pc) => pc.roleAssigned);
				if (flag)
				{
					bool flag2 = (GameState.IsMeeting && MeetingHudPatch.timeOpen > 5f) || GameState.IsHideNSeek || sender.IsInVent() || sender.shapeshifting || sender.inMovingPlat || sender.onLadder || sender.MyPhysics.Animations.IsPlayingAnyLadderAnimation();
					if (flag2)
					{
						bool flag3 = BetterNotificationManager.NotifyCheat(sender, string.Format(Translator.GetString("AntiCheat.InvalidActionRPC", null, false, true, false), Enum.GetName<RpcCalls>((RpcCalls)this.CallId)), "", true, false);
						if (flag3)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 7);
							defaultInterpolatedStringHandler.AppendFormatted<bool>(GameState.IsMeeting);
							defaultInterpolatedStringHandler.AppendLiteral(" && ");
							defaultInterpolatedStringHandler.AppendFormatted<bool>(MeetingHudPatch.timeOpen > 0.5f);
							defaultInterpolatedStringHandler.AppendLiteral(" || ");
							defaultInterpolatedStringHandler.AppendFormatted<bool>(sender.IsInVent());
							defaultInterpolatedStringHandler.AppendLiteral(" || ");
							defaultInterpolatedStringHandler.AppendFormatted<bool>(sender.shapeshifting);
							defaultInterpolatedStringHandler.AppendLiteral(" || ");
							defaultInterpolatedStringHandler.AppendFormatted<bool>(sender.inMovingPlat);
							defaultInterpolatedStringHandler.AppendLiteral(" || ");
							defaultInterpolatedStringHandler.AppendFormatted<bool>(sender.onLadder);
							defaultInterpolatedStringHandler.AppendLiteral(" || ");
							defaultInterpolatedStringHandler.AppendFormatted<bool>(sender.MyPhysics.Animations.IsPlayingAnyLadderAnimation());
							base.LogRpcInfo(defaultInterpolatedStringHandler.ToStringAndClear(), null);
						}
						return RPCHandler.CancelAsHost;
					}
					NetworkedPlayerInfo networkedPlayerInfo = reader.ReadPlayerDataId();
					bool flag4 = networkedPlayerInfo != null;
					if (flag4)
					{
						bool flag5 = !networkedPlayerInfo.IsDead || networkedPlayerInfo == sender.Data;
						if (flag5)
						{
							bool flag6 = BetterNotificationManager.NotifyCheat(sender, string.Format(Translator.GetString("AntiCheat.InvalidActionRPC", null, false, true, false), Enum.GetName<RpcCalls>((RpcCalls)this.CallId)), "", true, false);
							if (flag6)
							{
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(4, 2);
								defaultInterpolatedStringHandler2.AppendFormatted<bool>(!networkedPlayerInfo.IsDead);
								defaultInterpolatedStringHandler2.AppendLiteral(" || ");
								defaultInterpolatedStringHandler2.AppendFormatted<bool>(networkedPlayerInfo == sender.Data);
								base.LogRpcInfo(defaultInterpolatedStringHandler2.ToStringAndClear(), null);
							}
							return RPCHandler.CancelAsHost;
						}
					}
					else
					{
						bool flag7 = sender.RemainingEmergencies <= 0;
						if (flag7)
						{
							bool flag8 = BetterNotificationManager.NotifyCheat(sender, string.Format(Translator.GetString("AntiCheat.InvalidActionRPC", null, false, true, false), Enum.GetName<RpcCalls>((RpcCalls)this.CallId)), "", true, false);
							if (flag8)
							{
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(7, 3);
								defaultInterpolatedStringHandler3.AppendFormatted<int>(sender.RemainingEmergencies);
								defaultInterpolatedStringHandler3.AppendLiteral(" -> ");
								defaultInterpolatedStringHandler3.AppendFormatted<int>(GameOptionsManager.Instance.currentNormalGameOptions.NumEmergencyMeetings);
								defaultInterpolatedStringHandler3.AppendLiteral(" - ");
								defaultInterpolatedStringHandler3.AppendFormatted<bool>(sender.RemainingEmergencies <= 0);
								base.LogRpcInfo(defaultInterpolatedStringHandler3.ToStringAndClear(), null);
							}
							return RPCHandler.CancelAsHost;
						}
					}
					return true;
				}
			}
			bool flag9 = BetterNotificationManager.NotifyCheat(sender, string.Format(Translator.GetString("AntiCheat.InvalidActionRPC", null, false, true, false), Enum.GetName<RpcCalls>((RpcCalls)this.CallId)), "", true, true);
			if (flag9)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(4, 2);
				defaultInterpolatedStringHandler4.AppendFormatted<bool>(!GameState.IsInGamePlay);
				defaultInterpolatedStringHandler4.AppendLiteral(" || ");
				defaultInterpolatedStringHandler4.AppendFormatted<bool>(!BAUPlugin.AllPlayerControls.All((PlayerControl pc) => pc.roleAssigned));
				base.LogRpcInfo(defaultInterpolatedStringHandler4.ToStringAndClear(), null);
			}
			return RPCHandler.CancelAsHost;
		}
	}
}
