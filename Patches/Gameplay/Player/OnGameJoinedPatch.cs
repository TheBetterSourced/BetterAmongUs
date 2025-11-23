using System;
using BetterAmongUs.Modules;
using HarmonyLib;
using InnerNet;

namespace BetterAmongUs.Patches.Gameplay.Player
{
	// Token: 0x0200002D RID: 45
	[HarmonyPatch(typeof(AmongUsClient), "OnGameJoined")]
	internal static class OnGameJoinedPatch
	{
		// Token: 0x0600009A RID: 154 RVA: 0x00008134 File Offset: 0x00006334
		private static void Postfix()
		{
			bool flag = !GameState.IsVanillaServer;
			if (flag)
			{
				PlayerControl character = AmongUsClient.Instance.GetHost().Character;
				bool flag2 = character != null;
				if (flag2)
				{
					character.SetColor(-2);
				}
				bool flag3 = character != null;
				if (flag3)
				{
					character.SetColor(character.CurrentOutfit.ColorId);
				}
			}
			Logger.Log("Successfully joined " + GameCode.IntToGameName(AmongUsClient.Instance.GameId), "OnGameJoinedPatch", true, System.ConsoleColor.White, false);
		}
	}
}
