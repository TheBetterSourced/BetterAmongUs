using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BetterAmongUs.Data;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Items.Structs;
using BetterAmongUs.Managers;
using BetterAmongUs.Mono;
using InnerNet;
using BetterAmongUs.Patches.Gameplay.UI.Settings;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200005F RID: 95
	[RegisterRPCHandler]
	internal sealed class AUMChatHandler : RPCHandler
	{
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600021E RID: 542 RVA: 0x00010C80 File Offset: 0x0000EE80
		internal override byte CallId
		{
			get
			{
				return 101;
			}
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00010C94 File Offset: 0x0000EE94
		
		internal override void HandleCheatRpcCheck(PlayerControl sender, MessageReader reader)
		{
			string value = reader.ReadString();
			string text = reader.ReadString();
			reader.ReadInt32();
			bool flag = sender.BetterData().AntiCheatInfo.AUMChats.Count <= 0 || !(sender.BetterData().AntiCheatInfo.AUMChats.Last<string>() == text);
			if (flag)
			{
				Utils.AddChatPrivate(text ?? "", "<b><color=#870000>AUM Chat</color> - " + sender.GetPlayerNameAndColor() + "</b>", false);
				sender.BetterData().AntiCheatInfo.AUMChats.Add(text);
			}
			Logger.Log(sender.Data.PlayerName + " -> " + text, "AUMChatLog", true, System.ConsoleColor.White, false);
			bool flag2 = !BAUPlugin.AntiCheat.Value || !BetterGameSettings.DetectCheatClients.GetBool();
			if (!flag2)
			{
				bool flag3 = (!string.IsNullOrEmpty(value) || !string.IsNullOrEmpty(text)) && !BetterDataManager.BetterDataFile.AUMData.Any((UserInfo info) => info.CheckPlayerData(sender.Data));
				if (flag3)
				{
					sender.ReportPlayer((ReportReasons)2);
					HashSet<UserInfo> aumdata = BetterDataManager.BetterDataFile.AUMData;
					PlayerControl sender2 = sender;
					aumdata.Add(new UserInfo(((sender2 != null) ? sender2.BetterData().RealName : null) ?? sender.Data.PlayerName, sender.GetHashPuid(), sender.Data.FriendCode, "AUM Chat RPC"));
					BetterDataManager.BetterDataFile.Save();
					BetterNotificationManager.NotifyCheat(sender, Translator.GetString("AntiCheat.Cheat.AUM", null, false, true, false), Translator.GetString("AntiCheat.HasBeenDetectedWithCheat2", null, false, true, false), true, false);
				}
			}
		}
	}
}
