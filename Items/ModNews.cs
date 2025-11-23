using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AmongUs.Data;
using Assets.InnerNet;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Enums;
using BetterAmongUs.Modules;
using BetterAmongUs.Network.Configs;
using UnityEngine;

namespace BetterAmongUs.Items
{
	// Token: 0x020000AA RID: 170
	
	
	internal class ModNews
	{
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600031C RID: 796 RVA: 0x00015A38 File Offset: 0x00013C38
		internal NewsTypes NewsType { get; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600031D RID: 797 RVA: 0x00015A40 File Offset: 0x00013C40
		internal int Number { get; }

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600031E RID: 798 RVA: 0x00015A48 File Offset: 0x00013C48
		internal string Title { get; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600031F RID: 799 RVA: 0x00015A50 File Offset: 0x00013C50
		internal string SubTitle { get; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000320 RID: 800 RVA: 0x00015A58 File Offset: 0x00013C58
		internal string ShortTitle { get; }

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000321 RID: 801 RVA: 0x00015A60 File Offset: 0x00013C60
		// (set) Token: 0x06000322 RID: 802 RVA: 0x00015A68 File Offset: 0x00013C68
		public Dictionary<int, string> Contents { get; set; } = new Dictionary<int, string>();

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000323 RID: 803 RVA: 0x00015A71 File Offset: 0x00013C71
		internal string Date { get; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000324 RID: 804 RVA: 0x00015A79 File Offset: 0x00013C79
		internal static List<NewsData> NewsDataToProcess { get; } = new List<NewsData>();

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000325 RID: 805 RVA: 0x00015A80 File Offset: 0x00013C80
		internal static List<ModNews> AllModNews { get; } = new List<ModNews>();

		// Token: 0x06000326 RID: 806 RVA: 0x00015A88 File Offset: 0x00013C88
		internal ModNews(NewsTypes type, int number, string title, string subTitle, string shortTitle, Dictionary<int, string> contents, string date)
		{
			this.NewsType = type;
			this.Number = number;
			this.Title = title;
			this.SubTitle = subTitle;
			this.ShortTitle = shortTitle;
			this.Contents = contents;
			this.Date = date;
			ModNews.AllModNews.Add(this);
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00015AEC File Offset: 0x00013CEC
		internal Announcement ToAnnouncement()
		{
			Announcement announcement = new Announcement
			{
				Number = this.Number,
				Title = this.Title,
				SubTitle = this.SubTitle,
				ShortTitle = this.ShortTitle,
				Text = "Error processing translation!".ToColor(Color.red),
				Language = (uint)(int)DataManager.Settings.Language.CurrentLanguage,
				Date = this.Date,
				Id = "ModNews"
			};
			string text;
			bool flag = this.Contents.TryGetValue((int)Translator.GetTargetLanguageId(false), out text);
			if (flag)
			{
				announcement.Text = text;
			}
			else
			{
				string text2;
				bool flag2 = this.Contents.TryGetValue(0, out text2);
				if (flag2)
				{
					announcement.Text = text2;
				}
			}
			return announcement;
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00015BC4 File Offset: 0x00013DC4
		internal static void ProcessModNewsFiles()
		{
			ModNews.AllModNews.Clear();
			foreach (NewsData config in ModNews.NewsDataToProcess)
			{
				ModNews.ParseModNewsContent(config);
			}
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00015C28 File Offset: 0x00013E28
		private static void ParseModNewsContent(NewsData config)
		{
			bool flag = config.Id == 0U;
			if (!flag)
			{
				new ModNews((NewsTypes)config.Type, (int)config.Id, config.Title, config.SubTitle, config.ListTitle, config.Contents, config.Date);
			}
		}
	}
}
