using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace BetterAmongUs.Patches.Gameplay.UI
{
	// Token: 0x02000018 RID: 24
	internal static class MiniMapBehaviourPatch
	{
		// Token: 0x02000101 RID: 257
		
		
		[HarmonyPatch(typeof(MapBehaviour))]
		internal static class MapBehaviourPatch
		{
			// Token: 0x060005D3 RID: 1491 RVA: 0x00021F45 File Offset: 0x00020145
			[HarmonyPatch("ShowNormalMap")]
			[HarmonyPostfix]
			private static void ShowNormalMap_Postfix(MapBehaviour __instance)
			{
				__instance.ColorControl.SetColor(new Color(0.05f, 0.6f, 1f, 1f));
			}

			// Token: 0x060005D4 RID: 1492 RVA: 0x00021F6D File Offset: 0x0002016D
			[HarmonyPatch("ShowSabotageMap")]
			[HarmonyPostfix]
			private static void ShowSabotageMap_Postfix(MapBehaviour __instance)
			{
				__instance.ColorControl.SetColor(new Color(1f, 0.3f, 0f, 1f));
			}

			// Token: 0x060005D5 RID: 1493 RVA: 0x00021F95 File Offset: 0x00020195
			[HarmonyPatch("ShowCountOverlay")]
			[HarmonyPostfix]
			private static void ShowCountOverlay_Postfix(MapBehaviour __instance)
			{
				__instance.ColorControl.SetColor(new Color(0.2f, 0.5f, 0f, 1f));
			}
		}

		// Token: 0x02000102 RID: 258
		[HarmonyPatch(typeof(MapConsole))]
		internal static class MapConsolePatch
		{
			// Token: 0x060005D6 RID: 1494 RVA: 0x00021FBD File Offset: 0x000201BD
			[HarmonyPatch("Use")]
			[HarmonyPostfix]
			private static void ShowCountOverlay_Postfix()
			{
				MapBehaviour.Instance.ColorControl.SetColor(new Color(0.2f, 0.5f, 0f, 1f));
			}
		}
	}
}
