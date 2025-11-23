using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Modules;
using BetterAmongUs.Patches.Gameplay.UI.Settings;
using HarmonyLib;

namespace BetterAmongUs.Managers
{
	// Token: 0x020000A9 RID: 169
	[HarmonyPatch]
	internal static class PrivateOnlyLobbyManager
	{
		// Token: 0x0600031B RID: 795 RVA: 0x00015A04 File Offset: 0x00013C04
		
		[HarmonyPatch(typeof(PlayerControl))]
		[HarmonyPatch("Die")]
		[HarmonyPostfix]
		internal static void PlayerControlDie_Postfix(PlayerControl __instance)
		{
			bool flag = GameState.IsPrivateOnlyLobby && BetterGameSettings.RemovePetOnDeath.GetBool();
			if (flag)
			{
				__instance.RpcSetPet(PetData.EmptyId);
			}
		}
	}
}
