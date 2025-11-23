using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace BetterAmongUs.Patches.Gameplay.UI.Settings
{
	// Token: 0x02000023 RID: 35
	
	
	[HarmonyPatch(typeof(NumberOption))]
	internal static class NumberOptionPatch
	{
		// Token: 0x0600007C RID: 124 RVA: 0x00006D58 File Offset: 0x00004F58
		[HarmonyPatch("Increase")]
		[HarmonyPrefix]
		private static bool Increase_Prefix(NumberOption __instance)
		{
			int num = 1;
			bool key = Input.GetKey((KeyCode)304);
			if (key)
			{
				num = 5;
			}
			bool key2 = Input.GetKey((KeyCode)306);
			if (key2)
			{
				num = 10;
			}
			bool flag = __instance.Value + __instance.Increment * (float)num > __instance.ValidRange.max;
			if (flag)
			{
				__instance.Value = __instance.ValidRange.max;
			}
			else
			{
				__instance.Value = __instance.ValidRange.Clamp(__instance.Value + __instance.Increment * (float)num);
			}
			__instance.UpdateValue();
			__instance.OnValueChanged.Invoke(__instance);
			__instance.AdjustButtonsActiveState();
			return false;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00006E0C File Offset: 0x0000500C
		[HarmonyPatch("Decrease")]
		[HarmonyPrefix]
		private static bool Decrease_Prefix(NumberOption __instance)
		{
			int num = 1;
			bool key = Input.GetKey((KeyCode)304);
			if (key)
			{
				num = 5;
			}
			bool key2 = Input.GetKey((KeyCode)306);
			if (key2)
			{
				num = 10;
			}
			bool flag = __instance.Value - __instance.Increment * (float)num < __instance.ValidRange.min;
			if (flag)
			{
				__instance.Value = __instance.ValidRange.min;
			}
			else
			{
				__instance.Value = __instance.ValidRange.Clamp(__instance.Value - __instance.Increment * (float)num);
			}
			__instance.UpdateValue();
			__instance.OnValueChanged.Invoke(__instance);
			__instance.AdjustButtonsActiveState();
			return false;
		}
	}
}
