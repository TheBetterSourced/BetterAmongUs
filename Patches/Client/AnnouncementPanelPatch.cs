using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AmongUs.Data.Player;
using Assets.InnerNet;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items;
using BetterAmongUs.Items.Enums;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace BetterAmongUs.Patches.Client
{
	// Token: 0x02000032 RID: 50
	
	
	[HarmonyPatch]
	internal static class AnnouncementPanelPatch
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x00008650 File Offset: 0x00006850
		[HarmonyPatch(typeof(PlayerAnnouncementData), "SetAnnouncements")]
		[HarmonyPrefix]
		private static bool SetModAnnouncements(PlayerAnnouncementData __instance, [HarmonyArgument(0)] ref Il2CppReferenceArray<Announcement> aRange)
		{
			ModNews.ProcessModNewsFiles();
			ModNews.AllModNews.Sort((ModNews a1, ModNews a2) => DateTime.Compare(DateTime.Parse(a2.Date), DateTime.Parse(a1.Date)));
			List<Announcement> list = (from n in ModNews.AllModNews
			select n.ToAnnouncement()).ToList<Announcement>();
			using (IEnumerator<Announcement> enumerator = aRange.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Announcement news = enumerator.Current;
					bool flag = !ModNews.AllModNews.Any((ModNews x) => x.Number == news.Number);
					if (flag)
					{
						list.Add(news);
					}
				}
			}
			list.Sort((Announcement a1, Announcement a2) => DateTime.Compare(DateTime.Parse(a2.Date), DateTime.Parse(a1.Date)));
			aRange = new Il2CppReferenceArray<Announcement>((long)list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				aRange[i] = list[i];
			}
			return true;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000879C File Offset: 0x0000699C
		[HarmonyPatch(typeof(AnnouncementPanel), "SetUp")]
		[HarmonyPostfix]
		private static void SetUpPanel(AnnouncementPanel __instance, [HarmonyArgument(0)] Announcement announcement)
		{
			bool flag = announcement.Number >= 100000;
			if (flag)
			{
				GameObject gameObject = new GameObject("ModLabel");
				gameObject.transform.SetParent(__instance.transform);
				gameObject.transform.localPosition = new Vector3(-0.8f, 0.13f, 0.5f);
				gameObject.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
				SpriteRenderer spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
				ModNews modNews = ModNews.AllModNews.Find((ModNews a) => a.Number == announcement.Number);
				bool flag2 = modNews != null;
				if (flag2)
				{
					bool flag3 = modNews.NewsType == NewsTypes.BAU;
					if (flag3)
					{
						spriteRenderer.sprite = Utils.LoadSprite("BetterAmongUs.Resources.Images.BetterAmongUs-Icon.png", 1225f);
					}
					spriteRenderer.maskInteraction = (SpriteMaskInteraction)1;
				}
			}
		}
	}
}
