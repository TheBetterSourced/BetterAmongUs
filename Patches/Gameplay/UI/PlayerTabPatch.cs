using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BetterAmongUs.Data;
using BetterAmongUs.Data.Json;
using BetterAmongUs.Helpers;
using BetterAmongUs.Patches.Client;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BetterAmongUs.Patches.Gameplay.UI
{
	// Token: 0x0200001A RID: 26
	
	
	[HarmonyPatch(typeof(PlayerTab))]
	internal static class PlayerTabPatch
	{
		// Token: 0x0600006C RID: 108 RVA: 0x00005C24 File Offset: 0x00003E24
		[HarmonyPatch("OnEnable")]
		[HarmonyPrefix]
		private static void OnEnable_Postfix(PlayerTab __instance)
		{
			foreach (PassiveButton passiveButton in PlayerTabPatch.presetButtons.ToArray())
			{
				bool flag = !(passiveButton == null);
				if (flag)
				{
					UnityEngine.Object.Destroy(passiveButton.gameObject);
				}
			}
			PlayerTabPatch.presetButtons.Clear();
			for (int j = 0; j <= 5; j++)
			{
				int currentI = j;
				bool flag2 = currentI != 0;
				string text;
				if (flag2)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
					defaultInterpolatedStringHandler.AppendLiteral("Preset ");
					defaultInterpolatedStringHandler.AppendFormatted<int>(j);
					text = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					text = "Among Us Preset";
				}
				string name = text;
				PassiveButton item = __instance.CreateButton(name, new Vector3(2.5f, 1.55f - (float)currentI * 0.45f, 0f), delegate
				{
					bool flag3 = PlayerTabPatch.cooldown > 0f || BetterDataManager.BetterDataFile.SelectedOutfitPreset == currentI;
					if (!flag3)
					{
						PlayerTabPatch.cooldown = 0.5f;
						BetterDataManager.BetterDataFile.SelectedOutfitPreset = currentI;
						foreach (PassiveButton passiveButton2 in PlayerTabPatch.presetButtons)
						{
							bool flag4 = !(passiveButton2 == null);
							if (flag4)
							{
								passiveButton2.SetPassiveButtonHoverStateInactive();
							}
						}
						OutfitData data = OutfitData.GetOutfitData(currentI);
						data.Load(delegate
						{
							bool flag5 = PlayerTabPatch.LoadPlayerOutfit(data);
							if (flag5)
							{
								__instance.PlayerPreview.UpdateFromLocalPlayer(0);
							}
							else
							{
								__instance.PlayerPreview.UpdateFromDataManager(0);
							}
						});
					}
				});
				PlayerTabPatch.presetButtons.Add(item);
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00005D60 File Offset: 0x00003F60
		private static bool LoadPlayerOutfit(OutfitData data)
		{
			PlayerControl localPlayer = PlayerControl.LocalPlayer;
			bool flag = localPlayer != null;
			bool result;
			if (flag)
			{
				localPlayer.RpcSetHat(data.HatId);
				localPlayer.RpcSetPet(data.PetId);
				localPlayer.RpcSetSkin(data.SkinId);
				localPlayer.RpcSetVisor(data.VisorId);
				localPlayer.RpcSetNamePlate(data.NamePlateId);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00005DCC File Offset: 0x00003FCC
		private static PassiveButton CreateButton(this PlayerTab __instance, string name, Vector3 pos, Action callback)
		{
			PassiveButton passiveButton = UnityEngine.Object.Instantiate<PassiveButton>(MainMenuPatch.ButtonPrefab, __instance.transform);
			passiveButton.gameObject.SetActive(true);
			passiveButton.gameObject.SetLayers("UI");
			passiveButton.transform.localPosition = pos;
			passiveButton.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
			passiveButton.OnClick = new Button.ButtonClickedEvent();
			passiveButton.OnClick.AddListener(callback);
			passiveButton.DestroyTextTranslators();
			TextMeshPro componentInChildren = passiveButton.GetComponentInChildren<TextMeshPro>();
			bool flag = componentInChildren == null;
			PassiveButton result;
			if (flag)
			{
				result = passiveButton;
			}
			else
			{
				componentInChildren.SetText(name, true);
				result = passiveButton;
			}
			return result;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00005E80 File Offset: 0x00004080
		[HarmonyPatch("Update")]
		[HarmonyPrefix]
		private static void Updatee_Postfix(PlayerTab __instance)
		{
			bool flag = PlayerTabPatch.cooldown > 0f;
			if (flag)
			{
				PlayerTabPatch.cooldown -= Time.deltaTime;
			}
			else
			{
				PlayerTabPatch.cooldown = 0f;
			}
			for (int i = 0; i < PlayerTabPatch.presetButtons.Count; i++)
			{
				PassiveButton passiveButton = PlayerTabPatch.presetButtons[i];
				bool flag2 = !(passiveButton == null) && i == BetterDataManager.BetterDataFile.SelectedOutfitPreset;
				if (flag2)
				{
					passiveButton.SetPassiveButtonHoverStateActive();
				}
			}
		}

		// Token: 0x04000030 RID: 48
		private static List<PassiveButton> presetButtons = new List<PassiveButton>();

		// Token: 0x04000031 RID: 49
		private static float cooldown = 0f;
	}
}
