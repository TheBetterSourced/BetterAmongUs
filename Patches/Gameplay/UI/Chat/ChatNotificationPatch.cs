using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace BetterAmongUs.Patches.Gameplay.UI.Chat
{
	// Token: 0x02000026 RID: 38
	[HarmonyPatch(typeof(ChatNotification))]
	internal static class ChatNotificationPatch
	{
		// Token: 0x0600008B RID: 139 RVA: 0x000077F4 File Offset: 0x000059F4
		
		[HarmonyPatch("SetUp")]
		[HarmonyPostfix]
		private static void SetUp_Postfix(ChatNotification __instance)
		{
			__instance.GetComponent<AspectPosition>().DistanceFromEdge = new Vector3(-2.8f, 0.3f, -40f);
			__instance.transform.localScale = new Vector3(0.45f, 0.42f, 1f);
		}
	}
}
