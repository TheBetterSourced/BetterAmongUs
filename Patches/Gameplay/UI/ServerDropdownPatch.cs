using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BetterAmongUs.Patches.Gameplay.UI
{
	// Token: 0x0200001E RID: 30
	
	
	[HarmonyPatch]
	internal static class ServerDropdownPatch
	{
		// Token: 0x06000074 RID: 116 RVA: 0x000060B8 File Offset: 0x000042B8
		[HarmonyPatch(typeof(FindAGameManager))]
		[HarmonyPatch("Start")]
		[HarmonyPrefix]
		private static void Start_Prefix(FindAGameManager __instance)
		{
			AspectPosition component = __instance.serverDropdown.transform.parent.GetComponent<AspectPosition>();
			bool flag = component != null;
			if (flag)
			{
				component.Alignment = (AspectPosition.EdgeAlignments)8;
				component.anchorPoint = Vector3.zero;
				component.DistanceFromEdge = new Vector3(-1.2f, 0.3f, 0f);
				component.AdjustPosition();
			}
			__instance.modeText.transform.localPosition -= new Vector3(0.4f, 0f, 0f);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00006154 File Offset: 0x00004354
		[HarmonyPatch(typeof(ServerDropdown))]
		[HarmonyPatch("FillServerOptions")]
		[HarmonyPrefix]
		private static bool FillServerOptions_Prefix(ServerDropdown __instance)
		{
			__instance.background.size = new Vector2(5f, 1f);
			int num = 0;
			int num2 = 0;
			int num3 = (SceneManager.GetActiveScene().name == "FindAGame") ? 10 : 6;
			System.Collections.Generic.List<IRegionInfo> list = DestroyableSingleton<ServerManager>.Instance.AvailableRegions.OrderBy(new System.Func<IRegionInfo, bool>(ServerManager.DefaultRegions.Contains)).ToList<IRegionInfo>();
			int num4 = Mathf.Max(1, Mathf.CeilToInt((float)list.Count / (float)num3));
			int num5 = list.Count % num3;
			int num6 = (list.Count > num3) ? num3 : list.Count;
			foreach (IRegionInfo regionInfo in list)
			{
				bool flag = DestroyableSingleton<ServerManager>.Instance.CurrentRegion.Name == regionInfo.Name;
				if (flag)
				{
					__instance.defaultButtonSelected = __instance.firstOption;
					__instance.firstOption.ChangeButtonText(DestroyableSingleton<TranslationController>.Instance.GetStringWithDefault(regionInfo.TranslateName, regionInfo.Name, (Il2CppReferenceArray<Il2CppSystem.Object>)null));
				}
				else
				{
					IRegionInfo region = regionInfo;
					ServerListButton serverListButton = __instance.ButtonPool.Get<ServerListButton>();
					float num7 = ((float)num2 - (float)(num4 - 1) / 2f) * 3.5f;
					float num8 = __instance.y_posButton - 0.5f * (float)(num % num3);
					serverListButton.transform.localPosition = new Vector3(num7, num8, -1f);
					serverListButton.transform.localScale = Vector3.one;
					serverListButton.Text.enableAutoSizing = true;
					serverListButton.Text.text = DestroyableSingleton<TranslationController>.Instance.GetStringWithDefault(regionInfo.TranslateName, regionInfo.Name, (Il2CppReferenceArray<Il2CppSystem.Object>)null);
					serverListButton.Text.ForceMeshUpdate(false, false);
					serverListButton.Button.OnClick.RemoveAllListeners();
					serverListButton.Button.OnClick.AddListener((UnityEngine.Events.UnityAction)delegate()
					{
						__instance.ChooseOption(region);
					});
					__instance.controllerSelectable.Add(serverListButton.Button);
					num++;
					bool flag2 = num % num3 == 0;
					if (flag2)
					{
						num2++;
					}
				}
			}
			float num9 = 1.2f + 0.5f * (float)(num6 - 1);
			float num10 = (num4 > 1) ? (3.5f * (float)(num4 - 1) + __instance.background.size.x) : __instance.background.size.x;
			__instance.background.transform.localPosition = new Vector3(0f, __instance.initialYPos - (num9 - 1.2f) / 2f, 0f);
			__instance.background.size = new Vector2(num10, num9);
			return false;
		}
	}
}
