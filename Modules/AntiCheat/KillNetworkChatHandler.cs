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
using BetterAmongUs.Patches.Gameplay.UI.Settings;
using Hazel;

namespace BetterAmongUs.Modules.AntiCheat
{
	// Token: 0x0200007A RID: 122
	[RegisterRPCHandler]
	internal sealed class KillNetworkChatHandler : RPCHandler
	{
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000270 RID: 624 RVA: 0x000127E8 File Offset: 0x000109E8
		internal override byte CallId
		{
			get
			{
				return 119;
			}
		}

		// Token: 0x06000271 RID: 625 RVA: 0x000127FC File Offset: 0x000109FC
		
		internal override void HandleCheatRpcCheck(PlayerControl sender, MessageReader reader)
		{
			bool flag = !BAUPlugin.AntiCheat.Value || !BetterGameSettings.DetectCheatClients.GetBool();
			if (!flag)
			{
				bool flag2 = !BetterDataManager.BetterDataFile.KNData.Any((UserInfo info) => info.CheckPlayerData(sender.Data));
				if (flag2)
				{
					sender.ReportPlayer((InnerNet.ReportReasons)2);
					HashSet<UserInfo> kndata = BetterDataManager.BetterDataFile.KNData;
					PlayerControl sender2 = sender;
					kndata.Add(new UserInfo(((sender2 != null) ? sender2.BetterData().RealName : null) ?? sender.Data.PlayerName, sender.GetHashPuid(), sender.Data.FriendCode, "KillNetwork Chat RPC"));
					BetterDataManager.BetterDataFile.Save();
					BetterNotificationManager.NotifyCheat(sender, Translator.GetString("AntiCheat.Cheat.KNC", null, false, true, false), Translator.GetString("AntiCheat.HasBeenDetectedWithCheat2", null, false, true, false), true, false);
				}
			}
		}
	}
}
