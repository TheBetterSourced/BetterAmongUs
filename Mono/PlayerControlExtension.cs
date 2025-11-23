using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Modules;
using HarmonyLib;

namespace BetterAmongUs.Mono
{
	// Token: 0x02000050 RID: 80
	
	
	internal static class PlayerControlExtension
	{
		// Token: 0x0600018D RID: 397 RVA: 0x0000C7BC File Offset: 0x0000A9BC
		internal static ExtendedPlayerControl BetterPlayerControl(this PlayerControl player)
		{
			return MonoExtensionManager.Get<ExtendedPlayerControl>(player);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000C7D4 File Offset: 0x0000A9D4
		internal static ExtendedPlayerControl BetterPlayerControl(this PlayerPhysics playerPhysics)
		{
			return MonoExtensionManager.Get<ExtendedPlayerControl>(playerPhysics.myPlayer);
		}

		// Token: 0x02000137 RID: 311
		
		[HarmonyPatch(typeof(PlayerControl))]
		private class PlayerControlPatch
		{
			// Token: 0x06000684 RID: 1668 RVA: 0x000246F3 File Offset: 0x000228F3
			[HarmonyPatch("Awake")]
			[HarmonyPrefix]
			internal static void Awake_Prefix(PlayerControl __instance)
			{
				PlayerControlExtension.PlayerControlPatch.TryCreateExtendedPlayerControl(__instance);
			}

			// Token: 0x06000685 RID: 1669 RVA: 0x00024700 File Offset: 0x00022900
			internal static void TryCreateExtendedPlayerControl(PlayerControl pc)
			{
				bool flag = pc.BetterPlayerControl() == null;
				if (flag)
				{
					pc.gameObject.AddComponent<ExtendedPlayerControl>();
				}
			}
		}
	}
}
