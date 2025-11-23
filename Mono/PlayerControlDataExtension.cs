using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Modules;
using InnerNet;

namespace BetterAmongUs.Mono
{
	// Token: 0x0200004F RID: 79
	
	
	internal static class PlayerControlDataExtension
	{
		// Token: 0x06000189 RID: 393 RVA: 0x0000C728 File Offset: 0x0000A928
		internal static ExtendedPlayerInfo BetterData(this PlayerControl player)
		{
			return MonoExtensionManager.Get<ExtendedPlayerInfo>(player.Data);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000C748 File Offset: 0x0000A948
		internal static void BetterDataWait(this PlayerControl player, Action<ExtendedPlayerInfo> callback)
		{
			MonoExtensionManager.RunWhenNotNull<ExtendedPlayerInfo>(player, delegate
			{
				PlayerControl player2 = player;
				bool flag = player2 == null;
				ExtendedPlayerInfo result;
				if (flag)
				{
					result = null;
				}
				else
				{
					result = player2.BetterData();
				}
				return result;
			}, callback);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0000C77C File Offset: 0x0000A97C
		internal static ExtendedPlayerInfo BetterData(this NetworkedPlayerInfo data)
		{
			return MonoExtensionManager.Get<ExtendedPlayerInfo>(data);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000C794 File Offset: 0x0000A994
		internal static ExtendedPlayerInfo BetterData(this ClientData data)
		{
			return MonoExtensionManager.Get<ExtendedPlayerInfo>(Utils.PlayerFromClientId(data.Id).Data);
		}
	}
}
