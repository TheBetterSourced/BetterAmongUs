using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Modules;
using BetterAmongUs.Mono;
using HarmonyLib;

namespace BetterAmongUs.Patches.Gameplay.Player
{
	// Token: 0x0200002C RID: 44
	[HarmonyPatch(typeof(GameData), "ShowNotification")]
	internal static class GameDataShowNotificationPatch
	{
		// Token: 0x06000098 RID: 152 RVA: 0x00007F0C File Offset: 0x0000610C
		
		internal static void BetterShowNotification(NetworkedPlayerInfo playerData, DisconnectReasons reason = (DisconnectReasons)255, string forceReasonText = "")
		{
			bool flag = playerData.BetterData().AntiCheatInfo.BannedByAntiCheat || playerData.BetterData().HasShowDcMsg;
			if (!flag)
			{
				playerData.BetterData().HasShowDcMsg = true;
				string realName = playerData.BetterData().RealName;
				bool flag2 = forceReasonText != "";
				if (flag2)
				{
					string text = "<color=#ff0>" + playerData.BetterData().RealName + "</color> " + forceReasonText;
					Logger.Log(text, "Log", true, System.ConsoleColor.White, false);
					DestroyableSingleton<HudManager>.Instance.Notifier.AddDisconnectMessage(text);
				}
				else
				{
					bool flag3 = reason <= (DisconnectReasons)10;
					string text2;
					if (flag3)
					{
						switch (reason)
						{
						case (DisconnectReasons)6:
							text2 = string.Format(Translator.GetString("DisconnectReason.Banned", null, false, true, false), realName, AmongUsClient.Instance.GetHost().Character.Data.PlayerName);
							goto IL_1E2;
						case (DisconnectReasons)7:
							text2 = string.Format(Translator.GetString("DisconnectReason.Kicked", null, false, true, false), realName, AmongUsClient.Instance.GetHost().Character.Data.PlayerName);
							goto IL_1E2;
						case (DisconnectReasons)10:
							text2 = string.Format(Translator.GetString("DisconnectReason.Cheater", null, false, true, false), realName);
							goto IL_1E2;
						}
					}
					else
					{
						bool flag4 = reason == (DisconnectReasons)17;
						if (flag4)
						{
							text2 = string.Format(Translator.GetString("DisconnectReason.Error", null, false, true, false), realName);
							goto IL_1E2;
						}
						bool flag5 = reason == (DisconnectReasons)215;
						if (flag5)
						{
							text2 = string.Format(Translator.GetString("DisconnectReason.Disconnect", null, false, true, false), realName);
							goto IL_1E2;
						}
						bool flag6 = reason == (DisconnectReasons)255;
						if (flag6)
						{
							text2 = string.Format(Translator.GetString("DisconnectReason.Unknown", null, false, true, false), realName);
							goto IL_1E2;
						}
					}
					text2 = string.Format(Translator.GetString("DisconnectReason.Left", null, false, true, false), realName);
					IL_1E2:
					Logger.Log(text2, "Log", true, System.ConsoleColor.White, false);
					DestroyableSingleton<HudManager>.Instance.Notifier.AddDisconnectMessage(text2);
				}
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00008120 File Offset: 0x00006320
		internal static bool Prefix()
		{
			return false;
		}
	}
}
