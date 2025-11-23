using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace BetterAmongUs.Patches.Gameplay.UI
{
	// Token: 0x0200001B RID: 27
	[HarmonyPatch(typeof(RegionMenu))]
	internal static class RegionMenuPatch
	{
		// Token: 0x06000071 RID: 113 RVA: 0x00005F24 File Offset: 0x00004124
		
		[HarmonyPatch("OnEnable")]
		[HarmonyPostfix]
		private static void AdjustButtonPositions_Postfix(RegionMenu __instance)
		{
			int num = 6;
			float num2 = 0.6f;
			float num3 = 2.25f;
			Il2CppSystem.Collections.Generic.List<UiElement> controllerSelectable = __instance.controllerSelectable;
			int i;
			for (i = (controllerSelectable.Count + num - 1) / num; i > 4; i = (controllerSelectable.Count + num - 1) / num)
			{
				num++;
			}
			float num4 = (float)(i - 1) * num3;
			float num5 = (float)(num - 1) * num2;
			Vector3 vector;
			vector = new Vector3(-num4 / 2f, num5 / 2f, 0f);
			for (int j = 0; j < controllerSelectable.Count; j++)
			{
				int num6 = j / num;
				int num7 = j % num;
				controllerSelectable[j].transform.localPosition = vector + new Vector3((float)num6 * num3, -(float)num7 * num2, 0f);
			}
		}
	}
}
