using System;
using System.Runtime.CompilerServices;
using AmongUs.QuickChat;
using BetterAmongUs.Helpers;
using HarmonyLib;
using UnityEngine;

namespace BetterAmongUs.Patches.Gameplay.UI.Chat
{
	// Token: 0x02000028 RID: 40
	[HarmonyPatch]
	internal static class QuickChatPatch
	{
		// Token: 0x0200010D RID: 269
		[HarmonyPatch(typeof(QuickChatMenu))]
		internal static class QuickChatMenuPatch
		{
			// Token: 0x06000602 RID: 1538 RVA: 0x00023118 File Offset: 0x00021318
			
			[HarmonyPatch("Awake")]
			[HarmonyPrefix]
			private static void Awake_Prefix(QuickChatMenu __instance)
			{
				PassiveButton closeButton = __instance.closeButton;
				bool flag = closeButton == null;
				if (!flag)
				{
					GameObject gameObject = closeButton.gameObject;
					bool flag2 = gameObject == null;
					if (!flag2)
					{
						gameObject.SetUIColors(new string[]
						{
							"Icon"
						});
					}
				}
			}
		}

		// Token: 0x0200010E RID: 270
		[HarmonyPatch(typeof(QuickChatMenuLandingPage))]
		internal static class QuickChatMenuLandingPagePatch
		{
			// Token: 0x06000603 RID: 1539 RVA: 0x00023168 File Offset: 0x00021368
			
			[HarmonyPatch("Initialize")]
			[HarmonyPrefix]
			private static void Initialize_Prefix(QuickChatMenuLandingPage __instance)
			{
				QuickChatMenuLandingPageButton buttonTemplate = __instance.buttonTemplate;
				bool flag = buttonTemplate != null;
				if (flag)
				{
					PassiveButton button = buttonTemplate.Button;
					bool flag2 = button != null;
					if (flag2)
					{
						GameObject gameObject = button.gameObject;
						bool flag3 = gameObject != null;
						if (flag3)
						{
							gameObject.SetUIColors(new string[]
							{
								"Icon"
							});
						}
					}
				}
				QuickChatMenuLandingPageButton favoritesButton = __instance.favoritesButton;
				bool flag4 = favoritesButton != null;
				if (flag4)
				{
					PassiveButton button2 = favoritesButton.Button;
					bool flag5 = button2 != null;
					if (flag5)
					{
						GameObject gameObject2 = button2.gameObject;
						bool flag6 = gameObject2 != null;
						if (flag6)
						{
							gameObject2.SetUIColors(new string[]
							{
								"Icon"
							});
						}
					}
				}
				QuickChatMenuLandingPageButton remarksButton = __instance.remarksButton;
				bool flag7 = remarksButton == null;
				if (!flag7)
				{
					PassiveButton button3 = remarksButton.Button;
					bool flag8 = button3 == null;
					if (!flag8)
					{
						GameObject gameObject3 = button3.gameObject;
						bool flag9 = gameObject3 == null;
						if (!flag9)
						{
							gameObject3.SetUIColors(new string[]
							{
								"Icon"
							});
						}
					}
				}
			}
		}

		// Token: 0x0200010F RID: 271
		[HarmonyPatch(typeof(QuickChatMenuPhrasesPage))]
		internal static class QuickChatMenuPhrasesPagePatch
		{
			// Token: 0x06000604 RID: 1540 RVA: 0x00023290 File Offset: 0x00021490
			
			[HarmonyPatch("Awake")]
			[HarmonyPrefix]
			private static void Awake_Prefix(QuickChatMenuPhrasesPage __instance)
			{
				QuickChatMenuPhrasesPageCrewmateButton crewmateButtonTemplate = __instance.crewmateButtonTemplate;
				bool flag = crewmateButtonTemplate != null;
				if (flag)
				{
					PassiveButton button = crewmateButtonTemplate.Button;
					bool flag2 = button != null;
					if (flag2)
					{
						GameObject gameObject = button.gameObject;
						bool flag3 = gameObject != null;
						if (flag3)
						{
							gameObject.SetUIColors(new string[]
							{
								"Icon",
								"Background",
								"PlayerMask",
								"Skin",
								"Visor",
								"Back",
								"Front",
								"Normal",
								"Horse",
								"Seeker",
								"LongBoiBody",
								"LongHead",
								"LongNeck",
								"ForegroundNeck",
								"LongHands"
							});
						}
					}
				}
				QuickChatMenuPhrasesPagePhraseButton phraseButtonTemplate = __instance.phraseButtonTemplate;
				bool flag4 = phraseButtonTemplate == null;
				if (!flag4)
				{
					PassiveButton button2 = phraseButtonTemplate.Button;
					bool flag5 = button2 == null;
					if (!flag5)
					{
						GameObject gameObject2 = button2.gameObject;
						bool flag6 = gameObject2 == null;
						if (!flag6)
						{
							gameObject2.SetUIColors(new string[]
							{
								"Icon"
							});
						}
					}
				}
			}
		}
	}
}
