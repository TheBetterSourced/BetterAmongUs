using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using HarmonyLib;
using UnityEngine;

namespace BetterAmongUs.Patches.Client
{
	// Token: 0x02000039 RID: 57
	
	
	internal static class SplashIntroPatch
	{
		// Token: 0x04000066 RID: 102
		internal static bool Skip;

		// Token: 0x04000067 RID: 103
		internal static bool BetterIntro;

		// Token: 0x04000068 RID: 104
		internal static bool IsReallyDoneLoading;

		// Token: 0x04000069 RID: 105
		private static GameObject BetterLogo;

		// Token: 0x02000122 RID: 290
		
		[HarmonyPatch(typeof(SplashManager))]
		internal class SplashManagerPatch
		{
			// Token: 0x06000633 RID: 1587 RVA: 0x00023E58 File Offset: 0x00022058
			[HarmonyPatch("Start")]
			[HarmonyPrefix]
			private static void Start_Prefix(SplashManager __instance)
			{
				SplashIntroPatch.Skip = false;
				SplashIntroPatch.BetterIntro = false;
				SplashIntroPatch.IsReallyDoneLoading = false;
				GameObjectExtensions.SetLocalY(__instance.logoAnimFinish.transform.Find("BlackOverlay").transform, 100f);
			}

			// Token: 0x06000634 RID: 1588 RVA: 0x00023E94 File Offset: 0x00022094
			[HarmonyPatch("Update")]
			[HarmonyPrefix]
			private static bool Update_Prefix(SplashManager __instance)
			{
				bool skip = SplashIntroPatch.Skip;
				bool result;
				if (skip)
				{
					SplashIntroPatch.SplashManagerPatch.CheckIfDone(__instance, false);
					result = false;
				}
				else
				{
					bool flag = Time.time - __instance.startTime > 1.8f && SplashIntroPatch.BetterIntro;
					if (flag)
					{
						UnityEngine.Object.Destroy(__instance.logoAnimFinish.GetComponent<AudioSource>());
					}
					bool flag2 = (Input.GetKey((KeyCode)323) || Input.GetKey((KeyCode)324)) && SplashIntroPatch.SplashManagerPatch.CheckIfDone(__instance, true);
					if (flag2)
					{
						SplashIntroPatch.Skip = true;
						result = false;
					}
					else
					{
						bool flag3 = __instance.doneLoadingRefdata && !__instance.startedSceneLoad && Time.time - __instance.startTime > __instance.minimumSecondsBeforeSceneChange;
						if (flag3)
						{
							bool flag4 = !SplashIntroPatch.BetterIntro;
							if (flag4)
							{
								__instance.startTime = Time.time;
								__instance.logoAnimFinish.gameObject.SetActive(false);
								__instance.logoAnimFinish.gameObject.SetActive(true);
								GameObject gameObject = __instance.logoAnimFinish.transform.Find("LogoRoot/ISLogo").gameObject;
								SplashIntroPatch.BetterLogo = UnityEngine.Object.Instantiate<GameObject>(gameObject, gameObject.transform.parent);
								gameObject.DestroyObj();
								SplashIntroPatch.BetterLogo.name = "BetterLogo";
								SplashIntroPatch.BetterLogo.GetComponent<SpriteRenderer>().sprite = Utils.LoadSprite("BetterAmongUs.Resources.Images.BetterAmongUs-Logo.png", 150f);
								GameObjectExtensions.SetLocalY(__instance.logoAnimFinish.transform.Find("BlackOverlay").transform, 0f);
								SplashIntroPatch.BetterIntro = true;
								return false;
							}
							SplashIntroPatch.SplashManagerPatch.CheckIfDone(__instance, false);
						}
						result = false;
					}
				}
				return result;
			}

			// Token: 0x06000635 RID: 1589 RVA: 0x0002403C File Offset: 0x0002223C
			private static bool CheckIfDone(SplashManager __instance, bool isSkip = false)
			{
				bool flag = (Time.time - __instance.startTime > 2f && SplashIntroPatch.BetterIntro) || (isSkip && SplashIntroPatch.BetterIntro);
				bool result;
				if (flag)
				{
					SplashIntroPatch.IsReallyDoneLoading = true;
					__instance.sceneChanger.AllowFinishLoadingScene();
					__instance.startedSceneLoad = true;
					__instance.loadingObject.SetActive(true);
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}
		}
	}
}
