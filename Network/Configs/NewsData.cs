using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BetterAmongUs.Modules;

namespace BetterAmongUs.Network.Configs
{
	// Token: 0x02000046 RID: 70
	
	
	internal class NewsData
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x0000A693 File Offset: 0x00008893
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x0000A69B File Offset: 0x0000889B
		public bool Show { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000FA RID: 250 RVA: 0x0000A6A4 File Offset: 0x000088A4
		// (set) Token: 0x060000FB RID: 251 RVA: 0x0000A6AC File Offset: 0x000088AC
		public int Type { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000FC RID: 252 RVA: 0x0000A6B5 File Offset: 0x000088B5
		// (set) Token: 0x060000FD RID: 253 RVA: 0x0000A6BD File Offset: 0x000088BD
		public uint Id { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000FE RID: 254 RVA: 0x0000A6C6 File Offset: 0x000088C6
		// (set) Token: 0x060000FF RID: 255 RVA: 0x0000A6CE File Offset: 0x000088CE
		public string Title { get; set; } = string.Empty;

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000100 RID: 256 RVA: 0x0000A6D7 File Offset: 0x000088D7
		// (set) Token: 0x06000101 RID: 257 RVA: 0x0000A6DF File Offset: 0x000088DF
		public string SubTitle { get; set; } = string.Empty;

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000102 RID: 258 RVA: 0x0000A6E8 File Offset: 0x000088E8
		// (set) Token: 0x06000103 RID: 259 RVA: 0x0000A6F0 File Offset: 0x000088F0
		public string ListTitle { get; set; } = string.Empty;

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000104 RID: 260 RVA: 0x0000A6F9 File Offset: 0x000088F9
		// (set) Token: 0x06000105 RID: 261 RVA: 0x0000A701 File Offset: 0x00008901
		public string Date { get; set; } = string.Empty;

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000106 RID: 262 RVA: 0x0000A70A File Offset: 0x0000890A
		// (set) Token: 0x06000107 RID: 263 RVA: 0x0000A712 File Offset: 0x00008912
		public Dictionary<int, string> Contents { get; set; } = new Dictionary<int, string>();

		// Token: 0x06000108 RID: 264 RVA: 0x0000A71C File Offset: 0x0000891C
		internal static NewsData Serialize(string input)
		{
			NewsData newsData = new NewsData();
			NewsData result;
			try
			{
				Dictionary<string, string> dictionary = TextFileHandler.ParseYaml(input);
				string value;
				bool flag = dictionary.TryGetValue("show", out value);
				if (flag)
				{
					newsData.Show = bool.Parse(value);
				}
				string s;
				bool flag2 = dictionary.TryGetValue("type", out s);
				if (flag2)
				{
					newsData.Type = int.Parse(s);
				}
				string s2;
				bool flag3 = dictionary.TryGetValue("id", out s2);
				if (flag3)
				{
					newsData.Id = uint.Parse(s2);
				}
				string title;
				bool flag4 = dictionary.TryGetValue("title", out title);
				if (flag4)
				{
					newsData.Title = title;
				}
				string subTitle;
				bool flag5 = dictionary.TryGetValue("subtitle", out subTitle);
				if (flag5)
				{
					newsData.SubTitle = subTitle;
				}
				string listTitle;
				bool flag6 = dictionary.TryGetValue("listtitle", out listTitle);
				if (flag6)
				{
					newsData.ListTitle = listTitle;
				}
				string date;
				bool flag7 = dictionary.TryGetValue("date", out date);
				if (flag7)
				{
					newsData.Date = date;
				}
				foreach (KeyValuePair<string, int> keyValuePair in Translator.TranslateIdLookup)
				{
					string text;
					bool flag8 = dictionary.TryGetValue("content-" + keyValuePair.Key, out text);
					if (flag8)
					{
						newsData.Contents[keyValuePair.Value] = TextFileHandler.FormatToRichText(text.Replace("|", ""));
					}
				}
				result = newsData;
			}
			catch (System.Exception ex)
			{
				Logger.Error("Failed to manually deserialize YAML: " + ex.Message, "Error", false, true);
				result = null;
			}
			return result;
		}
	}
}
