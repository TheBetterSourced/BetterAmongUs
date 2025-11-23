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
	// Token: 0x0200009A RID: 154
	[RegisterRPCHandler]
	internal sealed class SickoHandler : RPCHandler
	{
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x00014034 File Offset: 0x00012234
		internal override byte CallId
		{
			get
			{
				return 164;
			}
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0001404C File Offset: 0x0001224C
		
		internal override void HandleCheatRpcCheck(PlayerControl sender, MessageReader reader)
		{
			bool flag = BAUPlugin.AntiCheat.Value && BetterGameSettings.DetectCheatClients.GetBool() && reader.BytesRemaining == 0 && !BetterDataManager.BetterDataFile.SickoData.Any((UserInfo info) => info.CheckPlayerData(sender.Data));
			if (flag)
			{
				sender.ReportPlayer((ReportReasons)2);
				HashSet<UserInfo> sickoData = BetterDataManager.BetterDataFile.SickoData;
				PlayerControl sender2 = sender;
				sickoData.Add(new UserInfo(((sender2 != null) ? sender2.BetterData().RealName : null) ?? sender.Data.PlayerName, sender.GetHashPuid(), sender.Data.FriendCode, "Sicko RPC"));
				BetterDataManager.BetterDataFile.Save();
				BetterNotificationManager.NotifyCheat(sender, Translator.GetString("AntiCheat.Cheat.Sicko", null, false, true, false), Translator.GetString("AntiCheat.HasBeenDetectedWithCheat2", null, false, true, false), true, false);
			}
		}
	}
}
