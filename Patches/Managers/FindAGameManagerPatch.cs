using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using HarmonyLib;
using InnerNet;
using TMPro;
using UnityEngine;

namespace BetterAmongUs.Patches.Managers
{
	// Token: 0x0200000C RID: 12
	
	
	[HarmonyPatch(typeof(FindAGameManager))]
	internal static class FindAGameManagerPatch
	{
		// Token: 0x06000046 RID: 70 RVA: 0x000031F4 File Offset: 0x000013F4
		[HarmonyPatch("Start")]
		[HarmonyPrefix]
		private static void Start_Prefix(FindAGameManager __instance)
		{
			__instance.refreshButton.gameObject.SetUIColors(Array.Empty<string>());
			__instance.BackButton.gameObject.SetUIColors(Array.Empty<string>());
			__instance.clearFilterButton.gameObject.SetUIColors(new string[]
			{
				"Disabled"
			});
			__instance.serverButton.gameObject.SetUIColors(new string[]
			{
				"Inactive",
				"Disabled",
				"Background"
			});
			__instance.serverButton.activeTextColor = Color.cyan * 0.3f;
			foreach (GameContainer gameContainer in __instance.gameContainers)
			{
				ButtonRolloverHandler component = gameContainer.GetComponent<ButtonRolloverHandler>();
				component.OverColor = component.OverColor * 0.6f + Color.green * 0.5f;
			}
			GameContainer gameContainer2 = __instance.gameContainers[4];
			GameObject gameObject = new GameObject("GameListScroller");
			gameObject.transform.SetParent(gameContainer2.transform.parent);
			FindAGameManagerPatch.Scroller = gameObject.AddComponent<Scroller>();
			FindAGameManagerPatch.Scroller.Inner = gameObject.transform;
			FindAGameManagerPatch.Scroller.MouseMustBeOverToScroll = true;
			BoxCollider2D boxCollider2D = gameContainer2.transform.parent.gameObject.AddComponent<BoxCollider2D>();
			boxCollider2D.size = new Vector2(100f, 100f);
			FindAGameManagerPatch.Scroller.ClickMask = boxCollider2D;
			FindAGameManagerPatch.Scroller.ScrollWheelSpeed = 0.3f;
			FindAGameManagerPatch.Scroller.SetYBoundsMin(0f);
			FindAGameManagerPatch.Scroller.SetYBoundsMax(3.5f);
			FindAGameManagerPatch.Scroller.allowY = true;
			foreach (GameContainer gameContainer3 in __instance.gameContainers)
			{
				gameContainer3.transform.SetParent(gameObject.transform);
				Vector3 position = gameContainer3.transform.position;
				gameContainer3.transform.position = new Vector3(position.x, position.y, 25f);
			}
			List<GameContainer> list = __instance.gameContainers.ToList<GameContainer>();
			for (int i = 0; i < 5; i++)
			{
				GameContainer gameContainer4 = UnityEngine.Object.Instantiate<GameContainer>(gameContainer2, gameObject.transform);
				Vector3 position2 = gameContainer4.transform.position;
				gameContainer4.transform.position = new Vector3(position2.x, position2.y - 0.75f * (float)(i + 1), 25f);
				list.Add(gameContainer4);
			}
			__instance.gameContainers = list.ToArray();
			SpriteRenderer spriteRenderer = FindAGameManagerPatch.CreateBlackSquareSprite();
			spriteRenderer.transform.SetParent(gameObject.transform.parent);
			spriteRenderer.transform.localPosition = new Vector3(0f, 3f, 1f);
			spriteRenderer.transform.localScale = new Vector3(1500f, 200f, 100f);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003550 File Offset: 0x00001750
		[HarmonyPatch("RefreshList")]
		[HarmonyPostfix]
		private static void RefreshList_Postfix(FindAGameManager __instance)
		{
			Scroller scroller = FindAGameManagerPatch.Scroller;
			bool flag = scroller == null;
			if (!flag)
			{
				scroller.ScrollRelative(new Vector2(0f, -100f));
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003588 File Offset: 0x00001788
		[HarmonyPatch("HandleList")]
		[HarmonyPostfix]
		private static void HandleList_Postfix(FindAGameManager __instance, HttpMatchmakerManager.FindGamesListFilteredResponse response)
		{
			__instance.ResetContainers();
			GameListing[] array = response.Games.ToArray();
			array = (from game in array
			orderby game.PlayerCount descending, game.TrueHostName
			select game).ToArray<GameListing>();
			int num = 0;
			int num2 = 0;
			while (num2 < __instance.gameContainers.Length && num2 < array.Count<GameListing>())
			{
				bool flag = array[num2].Options != null;
				if (flag)
				{
					__instance.gameContainers[num].gameObject.SetActive(true);
					__instance.gameContainers[num].SetGameListing(array[num2]);
					__instance.gameContainers[num].SetupGameInfo();
					num++;
				}
				num2++;
			}
			foreach (GameContainer gameContainer in __instance.gameContainers)
			{
				Transform transform = gameContainer.transform.Find("Container");
				Transform transform2 = transform.Find("TrueHostName_TMP");
				TextMeshPro textMeshPro = (transform2 != null) ? transform2.GetComponent<TextMeshPro>() : ((TextMeshPro)FindAGameManagerPatch.CreateNewTextMeshPro(transform));
				textMeshPro.font = gameContainer.capacity.font;
				textMeshPro.fontSize = 3f;
				textMeshPro.text = FindAGameManagerPatch.FormatGameInfoText(gameContainer.gameListing);
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003740 File Offset: 0x00001940
		private static TMP_Text CreateNewTextMeshPro(Transform parent)
		{
			Transform transform = new GameObject("TrueHostName_TMP").transform;
			transform.SetParent(parent, true);
			AspectPosition aspectPosition = transform.gameObject.AddComponent<AspectPosition>();
			aspectPosition.Alignment = (AspectPosition.EdgeAlignments)16;
			aspectPosition.anchorPoint = new Vector2(0.2f, 0.5f);
			aspectPosition.DistanceFromEdge = new Vector3(10.9f, -2.17f, -2f);
			aspectPosition.AdjustPosition();
			return transform.gameObject.AddComponent<TextMeshPro>();
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000037C4 File Offset: 0x000019C4
		private static string FormatGameInfoText(GameListing listing)
		{
			string value = (!string.IsNullOrEmpty(listing.TrueHostName)) ? listing.TrueHostName : listing.HostName;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 4);
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendFormatted(Environment.NewLine);
			defaultInterpolatedStringHandler.AppendLiteral("<size=65%>");
			defaultInterpolatedStringHandler.AppendFormatted(Utils.GetPlatformName(listing.Platform, false));
			defaultInterpolatedStringHandler.AppendLiteral(" (");
			defaultInterpolatedStringHandler.AppendFormatted(GameCode.IntToGameName(listing.GameId));
			defaultInterpolatedStringHandler.AppendLiteral(")");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003868 File Offset: 0x00001A68
		private static SpriteRenderer CreateBlackSquareSprite()
		{
			GameObject gameObject = new GameObject("CutOffTop");
			SpriteRenderer spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
			Texture2D texture2D = new Texture2D(100, 100);
			Color[] array = texture2D.GetPixels();
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Color.black;
			}
			texture2D.SetPixels(array);
			texture2D.Apply();
			Sprite sprite = Sprite.Create(texture2D, new Rect(0f, 0f, 1f, 1f), Vector2.one * 0.5f);
			spriteRenderer.sprite = sprite;
			gameObject.transform.localScale = new Vector3(100f, 100f, 1f);
			return spriteRenderer;
		}

		// Token: 0x04000025 RID: 37
		public static Scroller Scroller;
	}
}
