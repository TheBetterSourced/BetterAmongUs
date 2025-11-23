using System;
using System.Collections;
using System.Runtime.CompilerServices;
using BepInEx.Unity.IL2CPP.Utils;
using HarmonyLib;

namespace BetterAmongUs.Patches.Gameplay.UI
{
	// Token: 0x02000015 RID: 21
	
	
	[HarmonyPatch]
	internal static class IntroCutscenePatch
	{
		// Token: 0x06000064 RID: 100 RVA: 0x00005AC1 File Offset: 0x00003CC1
		[HarmonyPatch(typeof(IntroCutscene), "CoBegin")]
		[HarmonyPostfix]
		private static void ShowRole_MoveNext_Postfix(IntroCutscene __instance)
		{
			MonoBehaviourExtensions.StartCoroutine(__instance, IntroCutscenePatch.CoWaitForShowRole(__instance));
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00005AD1 File Offset: 0x00003CD1
		private static IEnumerator CoWaitForShowRole(IntroCutscene __instance)
		{
			yield break;
		}
	}
}
