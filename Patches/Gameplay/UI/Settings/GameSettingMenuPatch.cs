using System;
using System.Runtime.CompilerServices;
using AmongUs.GameOptions;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.OptionItems;
using BetterAmongUs.Items.OptionItems.NoneOption;
using BetterAmongUs.Modules;
using HarmonyLib;
using UnityEngine;

namespace BetterAmongUs.Patches.Gameplay.UI.Settings
{
	// Token: 0x02000022 RID: 34
	
	
	[HarmonyPatch(typeof(GameSettingMenu))]
	internal static class GameSettingMenuPatch
	{
		// Token: 0x06000079 RID: 121 RVA: 0x0000650C File Offset: 0x0000470C
		internal static void SetupSettings(bool IsPreload = false)
		{
			GameSettingMenuPatch.BetterSettingsTab = OptionTab.Create(3, "BetterSetting", "BetterSetting.Description", Color.green, false);
			OptionHeaderItem.Create(GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.MainHeader.AntiCheat", 0.35f, 0.8f);
			bool flag = IsPreload || GameState.IsHost;
			if (flag)
			{
				OptionTitleItem.Create(GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.TextHeader.HostOnly", 0.15f, 0.5f);
				BetterGameSettings.WhenCheating = OptionStringItem.Create(100, GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.Setting.WhenCheating", new string[]
				{
					"BetterSetting.Setting.WhenCheating.Notify",
					"BetterSetting.Setting.WhenCheating.Kick",
					"BetterSetting.Setting.WhenCheating.Ban"
				}, 2, null, false);
				BetterGameSettings.InvalidFriendCode = OptionCheckboxItem.Create(200, GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.Setting.InvalidFriendCode", true, null);
				BetterGameSettings.CancelInvalidSabotage = OptionCheckboxItem.Create(900, GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.Setting.CancelInvalidSabotage", true, null);
				BetterGameSettings.UseBanPlayerList = OptionCheckboxItem.Create(300, GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.Setting.UseBanPlayerList", true, null);
				BetterGameSettings.UseBanNameList = OptionCheckboxItem.Create(400, GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.Setting.UseBanNameList", true, null);
				BetterGameSettings.UseBanWordList = OptionCheckboxItem.Create(500, GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.Setting.UseBanWordList", true, null);
				BetterGameSettings.UseBanWordListOnlyLobby = OptionCheckboxItem.Create(1400, GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.Setting.UseBanWordListOnlyLobby", true, BetterGameSettings.UseBanWordList);
			}
			OptionTitleItem.Create(GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.TextHeader.Detections", 0.15f, 0.5f);
			BetterGameSettings.CensorDetectionReason = OptionCheckboxItem.Create(1300, GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.Setting.CensorDetectionReason", false, null);
			BetterGameSettings.DetectedLevelAbove = OptionIntItem.Create(600, GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.Setting.DetectedLevelAbove", new ValueTuple<int, int, int>(100, 5000, 5), 200, new ValueTuple<string, string>("Lv ", ""), null, false);
			BetterGameSettings.DetectCheatClients = OptionCheckboxItem.Create(700, GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.Setting.DetectCheatClients", true, null);
			BetterGameSettings.DetectInvalidRPCs = OptionCheckboxItem.Create(800, GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.Setting.DetectInvalidRPCs", true, null);
			bool flag2 = IsPreload || GameState.IsHost;
			if (flag2)
			{
				OptionHeaderItem.Create(GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.MainHeader.RoleAlgorithm", 0.35f, 0.8f);
				BetterGameSettings.RoleRandomizer = OptionStringItem.Create(1100, GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.Setting.RoleRandomizer", new string[]
				{
					"System.Random",
					"UnityEngine.Random"
				}, 0, null, false);
				BetterGameSettings.DesyncRoles = OptionCheckboxItem.Create(1200, GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.Setting.DesyncRoles", true, null);
			}
			bool flag3 = IsPreload || (GameState.IsHost && GameState.IsPrivateOnlyLobby);
			if (flag3)
			{
				bool flag4 = IsPreload || !GameState.IsHideNSeek;
				if (flag4)
				{
					OptionHeaderItem.Create(GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.MainHeader.Gameplay", 0.35f, 0.8f);
					BetterGameSettings.DisableSabotages = OptionCheckboxItem.Create(1500, GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.Setting.DisableSabotages", false, null);
					BetterGameSettings.RemovePetOnDeath = OptionCheckboxItem.Create(1600, GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.Setting.RemovePetOnDeath", false, null);
				}
				else
				{
					bool flag5 = IsPreload || GameState.IsHideNSeek;
					if (flag5)
					{
						OptionHeaderItem.Create(GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.MainHeader.HideNSeek", 0.35f, 0.8f);
						OptionTab betterSettingsTab = GameSettingMenuPatch.BetterSettingsTab;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
						defaultInterpolatedStringHandler.AppendLiteral("<color=");
						defaultInterpolatedStringHandler.AppendFormatted(((RoleTypes)1).GetRoleHex());
						defaultInterpolatedStringHandler.AppendLiteral(">");
						defaultInterpolatedStringHandler.AppendFormatted(Translator.GetString("3350", null, false, true, false));
						defaultInterpolatedStringHandler.AppendLiteral("</color>");
						OptionTitleItem.Create(betterSettingsTab, defaultInterpolatedStringHandler.ToStringAndClear(), 0.15f, 0.5f);
						BetterGameSettings.HideAndSeekImpNum = OptionIntItem.Create(1000, GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.Setting.HideAndSeekImpNum", new ValueTuple<int, int, int>(1, 5, 1), 1, default(ValueTuple<string, string>), null, false);
						BetterGameSettingsTemp.HideAndSeekImp2 = OptionPlayerItem.Create(0, GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.TempSetting.HideAndSeekImpNum", BetterGameSettings.HideAndSeekImpNum, true);
						BetterGameSettingsTemp.HideAndSeekImp2.ShowCondition = (() => BetterGameSettings.HideAndSeekImpNum.GetValue() >= 2);
						BetterGameSettingsTemp.HideAndSeekImp3 = OptionPlayerItem.Create(1, GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.TempSetting.HideAndSeekImpNum", BetterGameSettings.HideAndSeekImpNum, true);
						BetterGameSettingsTemp.HideAndSeekImp3.ShowCondition = (() => BetterGameSettings.HideAndSeekImpNum.GetValue() >= 3 && BetterGameSettingsTemp.HideAndSeekImp2.GetValue() != -1);
						BetterGameSettingsTemp.HideAndSeekImp4 = OptionPlayerItem.Create(2, GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.TempSetting.HideAndSeekImpNum", BetterGameSettings.HideAndSeekImpNum, true);
						BetterGameSettingsTemp.HideAndSeekImp4.ShowCondition = (() => BetterGameSettings.HideAndSeekImpNum.GetValue() >= 4 && BetterGameSettingsTemp.HideAndSeekImp2.GetValue() != -1 && BetterGameSettingsTemp.HideAndSeekImp3.GetValue() != -1);
						BetterGameSettingsTemp.HideAndSeekImp5 = OptionPlayerItem.Create(3, GameSettingMenuPatch.BetterSettingsTab, "BetterSetting.TempSetting.HideAndSeekImpNum", BetterGameSettings.HideAndSeekImpNum, true);
						BetterGameSettingsTemp.HideAndSeekImp5.ShowCondition = (() => BetterGameSettings.HideAndSeekImpNum.GetValue() >= 5 && BetterGameSettingsTemp.HideAndSeekImp2.GetValue() != -1 && BetterGameSettingsTemp.HideAndSeekImp3.GetValue() != -1 && BetterGameSettingsTemp.HideAndSeekImp4.GetValue() != -1);
					}
				}
			}
			GameSettingMenuPatch.BetterSettingsTab.UpdateVisuals();
		}

		// Token: 0x0600007A RID: 122 RVA: 0x000069F0 File Offset: 0x00004BF0
		[HarmonyPatch("Start")]
		[HarmonyPostfix]
		private static void Start_Postfix(GameSettingMenu __instance)
		{
			GameSettingMenuPatch.SetupSettings(false);
			GameObjectExtensions.SetLocalY(__instance.gameObject.transform, -0.1f);
			GameObject gameObject = __instance.gameObject.transform.Find("PanelSprite").gameObject;
			bool flag = gameObject != null;
			if (flag)
			{
				GameObjectExtensions.SetLocalY(gameObject.transform, -0.32f);
				gameObject.transform.localScale = new Vector3(gameObject.transform.localScale.x, 0.625f);
			}
			__instance.GamePresetsButton.OnMouseOver.RemoveAllListeners();
			__instance.GameSettingsButton.OnMouseOver.RemoveAllListeners();
			__instance.RoleSettingsButton.OnMouseOver.RemoveAllListeners();
			GameSettingMenuPatch.BetterSettingsTab.TabButton.transform.localPosition = GameSettingMenuPatch.BetterSettingsTab.TabButton.transform.localPosition - new Vector3(0f, 1.265f, 0f);
			bool flag2 = !GameState.IsHideNSeek && GameState.IsHost;
			if (flag2)
			{
				__instance.ChangeTab(1, false);
			}
			else
			{
				bool isHost = GameState.IsHost;
				if (isHost)
				{
					__instance.RoleSettingsButton.gameObject.SetActive(true);
					__instance.RoleSettingsButton.GetComponent<PassiveButton>().enabled = false;
					__instance.RoleSettingsButton.inactiveSprites.GetComponent<SpriteRenderer>().color = new Color(0.5f, 0.5f, 0.5f, 1f);
					__instance.ChangeTab(1, false);
				}
				else
				{
					__instance.GamePresetsButton.GetComponent<PassiveButton>().enabled = false;
					__instance.GameSettingsButton.GetComponent<PassiveButton>().enabled = false;
					__instance.RoleSettingsButton.GetComponent<PassiveButton>().enabled = false;
					__instance.GamePresetsButton.inactiveSprites.GetComponent<SpriteRenderer>().color = new Color(0.5f, 0.5f, 0.5f, 1f);
					__instance.GameSettingsButton.inactiveSprites.GetComponent<SpriteRenderer>().color = new Color(0.5f, 0.5f, 0.5f, 1f);
					__instance.RoleSettingsButton.inactiveSprites.GetComponent<SpriteRenderer>().color = new Color(0.5f, 0.5f, 0.5f, 1f);
					__instance.ChangeTab(3, false);
				}
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00006C48 File Offset: 0x00004E48
		[HarmonyPatch("ChangeTab")]
		[HarmonyPrefix]
		private static void ChangeTab_Prefix(GameSettingMenu __instance, [HarmonyArgument(0)] int tabNum, [HarmonyArgument(1)] bool previewOnly)
		{
			bool flag = GameSettingMenuPatch.BetterSettingsTab == null;
			if (!flag)
			{
				GameOptionsMenu autab = GameSettingMenuPatch.BetterSettingsTab.AUTab;
				bool flag2 = autab != null;
				if (flag2)
				{
					GameObject gameObject = autab.gameObject;
					bool flag3 = gameObject != null;
					if (flag3)
					{
						gameObject.SetActive(false);
					}
				}
				PassiveButton tabButton = GameSettingMenuPatch.BetterSettingsTab.TabButton;
				bool flag4 = tabButton != null;
				if (flag4)
				{
					tabButton.SelectButton(false);
				}
				if (previewOnly)
				{
					Controller.TouchType currentTouchType = Controller.currentTouchType;
				}
				bool flag5 = !previewOnly && tabNum == 3;
				if (flag5)
				{
					GameOptionsMenu autab2 = GameSettingMenuPatch.BetterSettingsTab.AUTab;
					bool flag6 = autab2 != null;
					if (flag6)
					{
						GameObject gameObject2 = autab2.gameObject;
						bool flag7 = gameObject2 != null;
						if (flag7)
						{
							gameObject2.SetActive(true);
						}
					}
					PassiveButton tabButton2 = GameSettingMenuPatch.BetterSettingsTab.TabButton;
					bool flag8 = tabButton2 != null;
					if (flag8)
					{
						tabButton2.SelectButton(true);
					}
					__instance.MenuDescriptionText.text = GameSettingMenuPatch.BetterSettingsTab.Description;
				}
			}
		}

		// Token: 0x04000047 RID: 71
		internal static OptionTab BetterSettingsTab;
	}
}
