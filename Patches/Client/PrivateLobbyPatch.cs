using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Modules;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BetterAmongUs.Patches.Client
{
	// Token: 0x02000038 RID: 56
	
	
	[HarmonyPatch]
	internal static class PrivateLobbyPatch
	{
		// Token: 0x060000BB RID: 187 RVA: 0x000096D8 File Offset: 0x000078D8
		[HarmonyPatch(typeof(CreateGameOptions))]
		[HarmonyPatch("Show")]
		[HarmonyPostfix]
		private static void CreateGameOptionsShow_Postfix(CreateGameOptions __instance)
		{
			bool flag = PrivateLobbyPatch.toggle != null;
			if (!flag)
			{
				PrivateLobbyPatch.buttons.Clear();
				PrivateLobbyPatch.toggle = UnityEngine.Object.Instantiate<GameObject>(__instance.AprilFoolsToggle, __instance.contentObjects.First<GameObject>().transform.parent);
				bool flag2 = PrivateLobbyPatch.toggle != null;
				if (flag2)
				{
					PrivateLobbyPatch.toggle.name = "PrivateOnlyLobby";
					PrivateLobbyPatch.buttons.Add(PrivateLobbyPatch.toggle.transform.Find("AprilOn").GetComponent<PassiveButton>());
					PrivateLobbyPatch.buttons.Add(PrivateLobbyPatch.toggle.transform.Find("AprilOff").GetComponent<PassiveButton>());
					bool flag3 = PrivateLobbyPatch.buttons.Count < 2;
					if (flag3)
					{
						return;
					}
					PrivateLobbyPatch.toggle.gameObject.SetActive(true);
					PassiveButton passiveButton = PrivateLobbyPatch.buttons[0];
					bool flag4 = passiveButton != null;
					if (flag4)
					{
						passiveButton.gameObject.SetActive(false);
						passiveButton.OnClick = new Button.ButtonClickedEvent();
						passiveButton.OnClick.AddListener((UnityEngine.Events.UnityAction)delegate()
						{
							PrivateLobbyPatch.TogglePrivateOnlyLobby(true);
						});
					}
					PassiveButton passiveButton2 = PrivateLobbyPatch.buttons[1];
					bool flag5 = passiveButton2 != null;
					if (flag5)
					{
						passiveButton2.gameObject.SetActive(false);
						passiveButton2.OnClick = new Button.ButtonClickedEvent();
						passiveButton2.OnClick.AddListener((UnityEngine.Events.UnityAction)delegate()
						{
							PrivateLobbyPatch.TogglePrivateOnlyLobby(false);
						});
					}
					AspectPosition aspectPosition = PrivateLobbyPatch.toggle.gameObject.AddComponent<AspectPosition>();
					aspectPosition.Alignment = (AspectPosition.EdgeAlignments)8;
					aspectPosition.DistanceFromEdge = new Vector3(0.4f, 1.62f, 0f);
					aspectPosition.AdjustPosition();
					Transform transform = PrivateLobbyPatch.toggle.transform.Find("BlackSquare/ModeText");
					TextMeshPro textMeshPro = (transform != null) ? transform.GetComponent<TextMeshPro>() : null;
					bool flag6 = textMeshPro != null;
					if (flag6)
					{
						textMeshPro.DestroyTextTranslators();
						textMeshPro.text = "Private Only Lobby";
						PrivateLobbyPatch.toggleText = textMeshPro;
					}
				}
				PrivateLobbyPatch.TogglePrivateOnlyLobby(BAUPlugin.PrivateOnlyLobby.Value);
			}
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00009930 File Offset: 0x00007B30
		private static void TogglePrivateOnlyLobby(bool modeOn)
		{
			bool flag = PrivateLobbyPatch.buttons.Count < 2;
			if (!flag)
			{
				PrivateLobbyPatch.buttons[0].gameObject.SetActive(true);
				PrivateLobbyPatch.buttons[1].gameObject.SetActive(true);
				PrivateLobbyPatch.buttons[0].SelectButton(false);
				PrivateLobbyPatch.buttons[1].SelectButton(false);
				if (modeOn)
				{
					PrivateLobbyPatch.buttons[0].SelectButton(true);
				}
				else
				{
					PrivateLobbyPatch.buttons[1].SelectButton(true);
				}
				BAUPlugin.PrivateOnlyLobby.Value = modeOn;
			}
		}

		// Token: 0x060000BD RID: 189 RVA: 0x000099E4 File Offset: 0x00007BE4
		[HarmonyPatch(typeof(LobbyInfoPane))]
		[HarmonyPatch("Update")]
		[HarmonyPostfix]
		private static void LobbyInfoPaneUpdate_Postfix(LobbyInfoPane __instance)
		{
			bool flag = BAUPlugin.PrivateOnlyLobby.Value && !GameState.IsLocalGame && GameState.IsHost;
			if (flag)
			{
				bool isGamePublic = AmongUsClient.Instance.IsGamePublic;
				if (isGamePublic)
				{
					AmongUsClient.Instance.ChangeGamePublic(false);
				}
				PassiveButton component = __instance.HostPrivateButton.GetComponent<PassiveButton>();
				bool flag2 = component != null;
				if (flag2)
				{
					component.DestroyMono();
					SpriteRenderer component2 = __instance.HostPrivateButton.transform.Find("Inactive").GetComponent<SpriteRenderer>();
					bool flag3 = component2 != null;
					if (flag3)
					{
						component2.color = new Color(0.35f, 1f, 1f, 1f);
					}
				}
			}
		}

		// Token: 0x04000063 RID: 99
		private static GameObject toggle;

		// Token: 0x04000064 RID: 100
		private static List<PassiveButton> buttons = new List<PassiveButton>();

		// Token: 0x04000065 RID: 101
		private static TextMeshPro toggleText;
	}
}
