using System;
using System.Linq;
using System.Runtime.CompilerServices;
using BetterAmongUs.Data;
using BetterAmongUs.Helpers;
using BetterAmongUs.Modules;
using BetterAmongUs.Patches.Gameplay.UI.Settings;
using HarmonyLib;
using InnerNet;

namespace BetterAmongUs.Patches.Gameplay.Player
{
	// Token: 0x0200002E RID: 46
	[HarmonyPatch(typeof(AmongUsClient), "OnPlayerJoined")]
	internal static class OnPlayerJoinedPatch
	{
		// Token: 0x0600009B RID: 155 RVA: 0x000081C0 File Offset: 0x000063C0
		
		private static void Postfix([HarmonyArgument(0)] ClientData client)
		{
			bool flag = client == null;
			if (!flag)
			{
				new LateTask(delegate()
				{
					bool isInGame = GameState.IsInGame;
					if (isInGame)
					{
						PlayerControl playerControl = Utils.PlayerFromClientId(client.Id);
						bool flag2 = playerControl == null || playerControl.Data == null;
						if (!flag2)
						{
							bool @bool = BetterGameSettings.UseBanPlayerList.GetBool();
							if (@bool)
							{
								bool flag3 = TextFileHandler.CompareStringMatch(BetterDataManager.banPlayerListFile, (from player in BAUPlugin.AllPlayerControls
								where player != null && player.Data != null
								select player.Data.FriendCode).Concat(from player in BAUPlugin.AllPlayerControls
								where player != null && player.Data != null
								select player.GetHashPuid()).ToArray<string>());
								if (flag3)
								{
									playerControl.Kick(true, Translator.GetString("AntiCheat.BanPlayerListMessage", null, false, true, false), false, true, false);
								}
							}
							bool flag4 = BetterGameSettings.UseBanNameList.GetBool() && playerControl.Data != null;
							if (flag4)
							{
								bool flag5 = TextFileHandler.CompareStringFilters(BetterDataManager.banNameListFile, new string[]
								{
									playerControl.Data.PlayerName
								});
								if (flag5)
								{
									playerControl.Kick(true, Translator.GetString("AntiCheat.BanPlayerListMessage", null, false, true, false), false, true, false);
								}
							}
						}
					}
				}, 2.5f, "OnPlayerJoinedPatch", false);
			}
		}
	}
}
