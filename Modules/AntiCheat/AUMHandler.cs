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
	// Token: 0x02000060 RID: 96
	[RegisterRPCHandler]
	internal sealed class AUMHandler : RPCHandler
	{
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000221 RID: 545 RVA: 0x00010E9C File Offset: 0x0000F09C
		internal override byte CallId
		{
			get
			{
				return 85;
			}
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00010EB0 File Offset: 0x0000F0B0
		
		internal override void HandleCheatRpcCheck(PlayerControl sender, MessageReader reader)
		{
			bool flag = BAUPlugin.AntiCheat.Value && BetterGameSettings.DetectCheatClients.GetBool() && reader.ReadByte() == sender.PlayerId && !BetterDataManager.BetterDataFile.AUMData.Any((UserInfo info) => info.CheckPlayerData(sender.Data));
			if (flag)
			{
				sender.ReportPlayer((ReportReasons)2);
				HashSet<UserInfo> aumdata = BetterDataManager.BetterDataFile.AUMData;
				PlayerControl sender2 = sender;
				aumdata.Add(new UserInfo(((sender2 != null) ? sender2.BetterData().RealName : null) ?? sender.Data.PlayerName, sender.GetHashPuid(), sender.Data.FriendCode, "AUM RPC"));
				BetterDataManager.BetterDataFile.Save();
				BetterNotificationManager.NotifyCheat(sender, Translator.GetString("AntiCheat.Cheat.AUM", null, false, true, false), Translator.GetString("AntiCheat.HasBeenDetectedWithCheat2", null, false, true, false), true, false);
			}
		}
	}
}
