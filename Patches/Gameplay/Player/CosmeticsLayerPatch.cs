using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using HarmonyLib;

namespace BetterAmongUs.Patches.Gameplay.Player
{
	// Token: 0x0200002A RID: 42
	[HarmonyPatch(typeof(CosmeticsLayer))]
	internal static class CosmeticsLayerPatch
	{
		// Token: 0x06000096 RID: 150 RVA: 0x00007E24 File Offset: 0x00006024
		
		[HarmonyPatch("GetColorBlindText")]
		[HarmonyPrefix]
		private static bool GetColorBlindText_Prefix(CosmeticsLayer __instance, ref string __result)
		{
			bool flag = __instance.bodyMatProperties.ColorId > Palette.PlayerColors.Length;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				string colorName = Palette.GetColorName(__instance.bodyMatProperties.ColorId);
				bool flag2 = !string.IsNullOrEmpty(colorName);
				if (flag2)
				{
					__result = (char.ToUpperInvariant(colorName[0]).ToString() + colorName.Substring(1).ToLowerInvariant()).ToColor(Palette.PlayerColors[__instance.bodyMatProperties.ColorId]);
				}
				else
				{
					__result = string.Empty;
				}
				result = false;
			}
			return result;
		}
	}
}
