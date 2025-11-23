using System;
using AmongUs.GameOptions;
using BetterAmongUs.Helpers;
using HarmonyLib;
using UnityEngine;

namespace BetterAmongUs.Modules
{
	// Token: 0x0200005D RID: 93
	[HarmonyPatch(typeof(HudManager), "Update")]
	internal static class Zoom
	{
		// Token: 0x06000219 RID: 537 RVA: 0x00010974 File Offset: 0x0000EB74
		internal static void Postfix()
		{
			bool flag = GameState.IsCanMove && !PlayerControl.LocalPlayer.Is((RoleTypes)4) && (!GameState.IsInGamePlay || !PlayerControl.LocalPlayer.IsAlive());
			if (flag)
			{
				bool flag2 = Camera.main.orthographicSize > 3f;
				if (flag2)
				{
					Zoom.resetButtons = true;
				}
				bool flag3 = Input.mouseScrollDelta.y > 0f && Camera.main.orthographicSize > 3f;
				if (flag3)
				{
					Zoom.SetZoomSize(false, false);
				}
				else
				{
					bool flag4 = Input.mouseScrollDelta.y < 0f && (GameState.IsDead || GameState.IsFreePlay || GameState.IsLobby) && Camera.main.orthographicSize < 18f;
					if (flag4)
					{
						Zoom.SetZoomSize(true, false);
					}
				}
				Flag.NewFlag("Zoom");
			}
			else
			{
				Flag.Run(delegate
				{
					Zoom.SetZoomSize(false, true);
				}, "Zoom", false);
			}
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00010A8C File Offset: 0x0000EC8C
		private static void SetZoomSize(bool times = false, bool reset = false)
		{
			float num = times ? 1.5f : 0.6666667f;
			if (reset)
			{
				Camera.main.orthographicSize = 3f;
				DestroyableSingleton<HudManager>.Instance.UICamera.orthographicSize = 3f;
				DestroyableSingleton<HudManager>.Instance.Chat.transform.localScale = Vector3.one;
				bool isMeeting = GameState.IsMeeting;
				if (isMeeting)
				{
					MeetingHud.Instance.transform.localScale = Vector3.one;
				}
			}
			else
			{
				Camera.main.orthographicSize *= num;
				DestroyableSingleton<HudManager>.Instance.UICamera.orthographicSize *= num;
			}
			HudManager instance = DestroyableSingleton<HudManager>.Instance;
			bool flag = instance != null;
			if (flag)
			{
				MeshRenderer shadowQuad = instance.ShadowQuad;
				bool flag2 = shadowQuad != null;
				if (flag2)
				{
					GameObject gameObject = shadowQuad.gameObject;
					bool flag3 = gameObject != null;
					if (flag3)
					{
						gameObject.SetActive((reset || Camera.main.orthographicSize == 3f) && PlayerControl.LocalPlayer.IsAlive());
					}
				}
			}
			bool flag4 = Zoom.resetButtons;
			if (flag4)
			{
				ResolutionManager.ResolutionChanged.Invoke((float)Screen.width / (float)Screen.height, Screen.width, Screen.height, Screen.fullScreen);
				Zoom.resetButtons = false;
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00010BE8 File Offset: 0x0000EDE8
		internal static void OnFixedUpdate()
		{
			HudManager instance = DestroyableSingleton<HudManager>.Instance;
			bool flag = instance == null;
			if (!flag)
			{
				MeshRenderer shadowQuad = instance.ShadowQuad;
				bool flag2 = shadowQuad == null;
				if (!flag2)
				{
					GameObject gameObject = shadowQuad.gameObject;
					bool flag3 = gameObject == null;
					if (!flag3)
					{
						gameObject.SetActive(Camera.main.orthographicSize == 3f && PlayerControl.LocalPlayer.IsAlive());
					}
				}
			}
		}

		// Token: 0x040000FC RID: 252
		private static bool resetButtons;
	}
}
