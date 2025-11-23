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
	// Token: 0x0200007B RID: 123
	[RegisterRPCHandler]
	internal sealed class KillNetworkHandler : RPCHandler
	{
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000273 RID: 627 RVA: 0x0001291C File Offset: 0x00010B1C
		internal override byte CallId
		{
			get
			{
				return 250;
			}
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00012934 File Offset: 0x00010B34
		
		internal override void HandleCheatRpcCheck(PlayerControl sender, MessageReader reader)
		{
			bool flag = BAUPlugin.AntiCheat.Value && BetterGameSettings.DetectCheatClients.GetBool() && !BetterDataManager.BetterDataFile.KNData.Any((UserInfo info) => info.CheckPlayerData(sender.Data));
			if (flag)
			{
				sender.ReportPlayer((InnerNet.ReportReasons)2);
				HashSet<UserInfo> kndata = BetterDataManager.BetterDataFile.KNData;
				PlayerControl sender2 = sender;
				kndata.Add(new UserInfo(((sender2 != null) ? sender2.BetterData().RealName : null) ?? sender.Data.PlayerName, sender.GetHashPuid(), sender.Data.FriendCode, "KillNetwork RPC"));
				BetterDataManager.BetterDataFile.Save();
				BetterNotificationManager.NotifyCheat(sender, Translator.GetString("AntiCheat.Cheat.KN", null, false, true, false), Translator.GetString("AntiCheat.HasBeenDetectedWithCheat2", null, false, true, false), true, false);
			}
		}
	}
}
