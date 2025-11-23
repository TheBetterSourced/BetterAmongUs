using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Managers;
using BetterAmongUs.Modules.AntiCheat;
using BetterAmongUs.Patches.Client;
using HarmonyLib;
using UnityEngine;

namespace BetterAmongUs.Patches.Managers
{
	// Token: 0x02000010 RID: 16
	[HarmonyPatch(typeof(ModManager))]
	internal static class ModManagerPatch
	{
		// Token: 0x0600005A RID: 90 RVA: 0x00004920 File Offset: 0x00002B20
		
		[HarmonyPatch("LateUpdate")]
		[HarmonyPostfix]
		private static void LateUpdate_Postfix(ModManager __instance)
		{
			bool isReallyDoneLoading = SplashIntroPatch.IsReallyDoneLoading;
			if (isReallyDoneLoading)
			{
				__instance.ShowModStamp();
			}
			bool active = __instance.ModStamp.gameObject.active;
			if (active)
			{
				__instance.ModStamp.GetComponent<SpriteRenderer>().sprite = Utils.LoadSprite("BetterAmongUs.Resources.Images.BetterAmongUs-Mod.png", 250f);
			}
			BetterAntiCheat.Update();
			LateTask.Update(Time.deltaTime);
			BetterNotificationManager.Update();
		}
	}
}
