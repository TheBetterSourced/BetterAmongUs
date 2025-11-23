using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Modules;
using BetterAmongUs.Network;
using BetterAmongUs.Network.Configs;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BetterAmongUs.Patches.Client
{
	// Token: 0x02000036 RID: 54
	
	
	[HarmonyPatch(typeof(MainMenuManager))]
	internal static class MainMenuPatch
	{
		// Token: 0x060000AE RID: 174 RVA: 0x00008C0C File Offset: 0x00006E0C
		[HarmonyPatch("LateUpdate")]
		[HarmonyPostfix]
		private static void LateUpdate_Postfix(MainMenuManager __instance)
		{
			bool flag = BannedUserData.IsBanned || FileChecker.HasUnauthorizedFileOrMod;
			if (flag)
			{
				__instance.playButton.enabled = false;
				bool flag2 = MainMenuPatch.sprite == null;
				if (flag2)
				{
					MainMenuPatch.sprite = __instance.playButton.transform.Find("Inactive").GetComponent<SpriteRenderer>();
				}
				bool flag3 = MainMenuPatch.sprite != null;
				if (flag3)
				{
					MainMenuPatch.sprite.color = new Color(0.7f, 0.7f, 0.7f);
					ObjectHelper.AddColor(MainMenuPatch.sprite, null);
				}
				SceneManager.s_AllowLoadScene = false;
			}
			else
			{
				__instance.playButton.enabled = true;
				bool flag4 = MainMenuPatch.sprite == null;
				if (flag4)
				{
					MainMenuPatch.sprite = __instance.playButton.transform.Find("Inactive").GetComponent<SpriteRenderer>();
				}
				bool flag5 = MainMenuPatch.sprite != null;
				if (flag5)
				{
					MainMenuPatch.sprite.color = Color.white;
					ObjectHelper.AddColor(MainMenuPatch.sprite, null);
				}
				SceneManager.s_AllowLoadScene = true;
			}
			foreach (PassiveButton passiveButton in new List<PassiveButton>(13)
			{
				__instance.playButton,
				__instance.inventoryButton,
				__instance.shopButton,
				__instance.playLocalButton,
				__instance.PlayOnlineButton,
				__instance.backButtonOnline,
				__instance.newsButton,
				__instance.myAccountButton,
				__instance.settingsButton,
				__instance.howToPlayButton,
				__instance.freePlayButton,
				__instance.accountCTAButton,
				__instance.accountStatsButton
			})
			{
				GameObject gameObject = passiveButton.gameObject;
				bool flag6 = gameObject != null;
				if (flag6)
				{
					gameObject.SetUIColors((SpriteRenderer sprite) => sprite.color == Color.white, new string[]
					{
						"Icon",
						"Background"
					});
				}
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00008E80 File Offset: 0x00007080
		[HarmonyPatch("Start")]
		[HarmonyPostfix]
		private static void Start_Postfix(MainMenuManager __instance)
		{
			GameObject gameObject = GameObject.Find("LeftPanel/Sizer/LOGO-AU");
			GameObject gameObject2 = gameObject.transform.parent.gameObject;
			gameObject2.transform.localPosition = new Vector3(gameObject2.transform.localPosition.x, gameObject2.transform.localPosition.y - 0.035f, gameObject2.transform.localPosition.z);
			gameObject2.transform.position = new Vector3(gameObject2.transform.position.x, gameObject2.transform.position.y, -0.5f);
			gameObject.transform.localScale = new Vector3(0.003f, 0.0025f, 0f);
			gameObject.GetComponent<SpriteRenderer>().sprite = Utils.LoadSprite("BetterAmongUs.Resources.Images.BetterAmongUs-Logo.png", 1f);
			Transform transform = __instance.transform.Find("MainUI/AspectScaler/BackgroundTexture");
			bool flag = transform != null;
			if (flag)
			{
				GameObject gameObject3 = transform.gameObject;
				bool flag2 = gameObject3 != null;
				if (flag2)
				{
					gameObject3.SetSpriteColors(delegate(SpriteRenderer sprite)
					{
						ObjectHelper.AddColor(sprite, null);
					});
				}
			}
			bool flag3 = MainMenuPatch.ButtonPrefab == null;
			if (flag3)
			{
				MainMenuPatch.ButtonPrefab = UnityEngine.Object.Instantiate<PassiveButton>(__instance.inventoryButton);
				MainMenuPatch.ButtonPrefab.gameObject.SetActive(false);
				UnityEngine.Object.DontDestroyOnLoad(MainMenuPatch.ButtonPrefab);
			}
			UpdateManager instance = UpdateManager.Instance;
			bool flag4 = instance == null;
			if (!flag4)
			{
				instance.OnMainMenu();
			}
		}

		// Token: 0x04000055 RID: 85
		private static SpriteRenderer sprite;

		// Token: 0x04000056 RID: 86
		internal static PassiveButton ButtonPrefab;
	}
}
