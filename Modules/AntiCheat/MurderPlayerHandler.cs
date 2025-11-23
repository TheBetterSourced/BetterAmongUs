using System;
using System.Runtime.CompilerServices;
using AmongUs.GameOptions;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Managers;
using BetterAmongUs.Mono;
using Hazel;
using InnerNet;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200007D RID: 125
	
	
	[RegisterRPCHandler]
	internal sealed class MurderPlayerHandler : RPCHandler
	{
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000278 RID: 632 RVA: 0x00012A68 File Offset: 0x00010C68
		internal override byte CallId
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00012A7C File Offset: 0x00010C7C
		internal override bool HandleAntiCheatCancel(PlayerControl player, MessageReader reader)
		{
			PlayerControl playerControl = MessageExtensions.ReadNetObject<PlayerControl>(reader);
			bool flag = playerControl != null && playerControl.IsLocalPlayer() && GameOptionsManager.Instance.CurrentGameOptions.GetFloat((FloatOptionNames)1) > 2.5f;
			if (flag)
			{
				ExtendedAntiCheatInfo antiCheatInfo = playerControl.BetterData().AntiCheatInfo;
				int timesAttemptedKilled = antiCheatInfo.TimesAttemptedKilled;
				antiCheatInfo.TimesAttemptedKilled = timesAttemptedKilled + 1;
				bool flag2 = playerControl.BetterData().AntiCheatInfo.TimesAttemptedKilled >= 5 && !playerControl.IsAlive();
				if (flag2)
				{
					bool flag3 = BetterNotificationManager.NotifyCheat(player, string.Format(Translator.GetString("AntiCheat.InvalidAction", null, false, true, false), Translator.GetString("AntiCheat.TryBanExploit", null, false, true, false)), "", true, false);
					if (flag3)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 2);
						defaultInterpolatedStringHandler.AppendFormatted<bool>(playerControl.BetterData().AntiCheatInfo.TimesAttemptedKilled >= 5);
						defaultInterpolatedStringHandler.AppendLiteral(" && ");
						defaultInterpolatedStringHandler.AppendFormatted<bool>(!playerControl.IsAlive());
						base.LogRpcInfo(defaultInterpolatedStringHandler.ToStringAndClear(), null);
					}
					return false;
				}
				bool flag4 = !playerControl.IsAlive();
				if (flag4)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00012BB8 File Offset: 0x00010DB8
		internal override void HandleAntiCheat(PlayerControl sender, MessageReader reader)
		{
			PlayerControl playerControl = MessageExtensions.ReadNetObject<PlayerControl>(reader);
			bool flag = playerControl != null && (!sender.IsImpostorTeam() || !sender.IsAlive() || sender.IsInVanish() || playerControl.IsImpostorTeam()) && BetterNotificationManager.NotifyCheat(sender, base.GetFormatActionText(), "", true, false);
			if (flag)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 4);
				defaultInterpolatedStringHandler.AppendFormatted<bool>(!sender.IsImpostorTeam());
				defaultInterpolatedStringHandler.AppendLiteral(" || ");
				defaultInterpolatedStringHandler.AppendFormatted<bool>(sender.IsInVanish());
				defaultInterpolatedStringHandler.AppendLiteral(" || ");
				defaultInterpolatedStringHandler.AppendFormatted<bool>(!playerControl.IsAlive());
				defaultInterpolatedStringHandler.AppendLiteral(" || ");
				defaultInterpolatedStringHandler.AppendFormatted<bool>(playerControl.IsImpostorTeam());
				base.LogRpcInfo(defaultInterpolatedStringHandler.ToStringAndClear(), null);
			}
		}
	}
}
