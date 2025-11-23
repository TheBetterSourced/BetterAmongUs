using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Mono;
using HarmonyLib;

namespace BetterAmongUs.Patches.Gameplay
{
	// Token: 0x02000014 RID: 20
	internal static class RolePatch
	{
		// Token: 0x020000FF RID: 255
		[HarmonyPatch(typeof(NoisemakerRole))]
		internal static class NoisemakerRolePatch
		{
			// Token: 0x060005CC RID: 1484 RVA: 0x00021EA4 File Offset: 0x000200A4
			
			[HarmonyPatch("OnDeath")]
			[HarmonyPrefix]
			private static bool NotifyOfDeath_Prefix(NoisemakerRole __instance)
			{
				bool hasNoisemakerNotify = __instance.Player.BetterData().RoleInfo.HasNoisemakerNotify;
				bool result;
				if (hasNoisemakerNotify)
				{
					result = false;
				}
				else
				{
					__instance.Player.BetterData().RoleInfo.HasNoisemakerNotify = true;
					result = true;
				}
				return result;
			}
		}
	}
}
