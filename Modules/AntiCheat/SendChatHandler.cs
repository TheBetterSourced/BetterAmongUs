using System;
using System.Runtime.CompilerServices;
using AmongUs.Data;
using BetterAmongUs.Data;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Managers;
using BetterAmongUs.Patches.Gameplay.UI.Settings;
using Hazel;
using InnerNet;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x02000084 RID: 132
	
	
	[RegisterRPCHandler]
	internal sealed class SendChatHandler : RPCHandler
	{
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600029C RID: 668 RVA: 0x00013700 File Offset: 0x00011900
		internal override byte CallId
		{
			get
			{
				return 13;
			}
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00013714 File Offset: 0x00011914
		internal override void Handle(PlayerControl sender, MessageReader reader)
		{
			string text = reader.ReadString();
			bool flag = BetterGameSettings.UseBanWordList.GetBool() && (!BetterGameSettings.UseBanWordListOnlyLobby.GetBool() || GameState.IsLobby) && TextFileHandler.CompareStringFilters(BetterDataManager.banWordListFile, text.Split(' ', StringSplitOptions.None));
			if (flag)
			{
				sender.Kick(false, "has been kicked due to\nchat message containing a banned word!", false, false, false);
			}
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00013774 File Offset: 0x00011974
		internal override void HandleAntiCheat(PlayerControl sender, MessageReader reader)
		{
			bool flag = ((sender.IsAlive() && GameState.IsInGamePlay && !GameState.IsMeeting && !GameState.IsExilling) || DataManager.Settings.Multiplayer.ChatMode == (InnerNet.QuickChatModes)2) && BetterNotificationManager.NotifyCheat(sender, base.GetFormatActionText(), "", true, false);
			if (flag)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 5);
				defaultInterpolatedStringHandler.AppendFormatted<bool>(sender.IsAlive());
				defaultInterpolatedStringHandler.AppendLiteral(" && ");
				defaultInterpolatedStringHandler.AppendFormatted<bool>(GameState.IsInGamePlay);
				defaultInterpolatedStringHandler.AppendLiteral(" && ");
				defaultInterpolatedStringHandler.AppendFormatted<bool>(!GameState.IsMeeting);
				defaultInterpolatedStringHandler.AppendLiteral(" && ");
				defaultInterpolatedStringHandler.AppendFormatted<bool>(!GameState.IsExilling);
				defaultInterpolatedStringHandler.AppendLiteral(" || ");
				defaultInterpolatedStringHandler.AppendFormatted<bool>(DataManager.Settings.Multiplayer.ChatMode == (InnerNet.QuickChatModes)2);
				base.LogRpcInfo(defaultInterpolatedStringHandler.ToStringAndClear(), null);
			}
		}
	}
}
