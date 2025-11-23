using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace BetterAmongUs.Patches.Gameplay.UI
{
	// Token: 0x0200001D RID: 29
	[HarmonyPatch(typeof(RoomTracker))]
	internal static class RoomTrackerPatch
	{
		// Token: 0x06000073 RID: 115 RVA: 0x00006040 File Offset: 0x00004240
		
		[HarmonyPatch("Awake")]
		[HarmonyPostfix]
		private static void Awake_Postfix(RoomTracker __instance)
		{
			Transform parent = __instance.transform.parent;
			GameObject gameObject = new GameObject("RoomTrackerHolder");
			gameObject.transform.SetParent(parent);
			__instance.transform.SetParent(gameObject.transform);
			AspectPosition aspectPosition = gameObject.AddComponent<AspectPosition>();
			aspectPosition.Alignment = (AspectPosition.EdgeAlignments)4;
			aspectPosition.DistanceFromEdge = new Vector3(0f, 3f, 0f);
			aspectPosition.updateAlways = true;
		}
	}
}
