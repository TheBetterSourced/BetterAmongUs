using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace BetterAmongUs.Network.Configs
{
	// Token: 0x02000047 RID: 71
	
	
	[Serializable]
	internal class UpdateData
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600010A RID: 266 RVA: 0x0000A93C File Offset: 0x00008B3C
		// (set) Token: 0x0600010B RID: 267 RVA: 0x0000A944 File Offset: 0x00008B44
		[JsonPropertyName("dllLink")]
		public string DllLink { get; set; } = string.Empty;

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600010C RID: 268 RVA: 0x0000A94D File Offset: 0x00008B4D
		// (set) Token: 0x0600010D RID: 269 RVA: 0x0000A955 File Offset: 0x00008B55
		[JsonPropertyName("version")]
		public string Version { get; set; } = string.Empty;

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600010E RID: 270 RVA: 0x0000A95E File Offset: 0x00008B5E
		// (set) Token: 0x0600010F RID: 271 RVA: 0x0000A966 File Offset: 0x00008B66
		[JsonPropertyName("releaseType")]
		public int ReleaseType { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000110 RID: 272 RVA: 0x0000A96F File Offset: 0x00008B6F
		// (set) Token: 0x06000111 RID: 273 RVA: 0x0000A977 File Offset: 0x00008B77
		[JsonPropertyName("isHotfix")]
		public bool IsHotfix { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000112 RID: 274 RVA: 0x0000A980 File Offset: 0x00008B80
		// (set) Token: 0x06000113 RID: 275 RVA: 0x0000A988 File Offset: 0x00008B88
		[JsonPropertyName("hotfixNumber")]
		public int HotfixNumber { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000114 RID: 276 RVA: 0x0000A991 File Offset: 0x00008B91
		// (set) Token: 0x06000115 RID: 277 RVA: 0x0000A999 File Offset: 0x00008B99
		[JsonPropertyName("betaNumber")]
		public int BetaNumber { get; set; }

		// Token: 0x06000116 RID: 278 RVA: 0x0000A9A4 File Offset: 0x00008BA4
		internal bool IsNewUpdate()
		{
			bool result;
			try
			{
				Version v = new Version(this.Version);
				Version v2 = new Version("1.3.0");
				bool flag = v > v2;
				if (flag)
				{
					result = true;
				}
				else
				{
					bool flag2 = v < v2;
					if (flag2)
					{
						result = false;
					}
					else
					{
						ReleaseTypes releaseType = (ReleaseTypes)this.ReleaseType;
						ReleaseTypes releaseBuildType = ModInfo.ReleaseBuildType;
						bool flag3 = releaseType == ReleaseTypes.Release && releaseBuildType == ReleaseTypes.Beta;
						if (flag3)
						{
							result = true;
						}
						else
						{
							bool flag4 = releaseType == ReleaseTypes.Beta && releaseBuildType == ReleaseTypes.Release;
							if (flag4)
							{
								result = false;
							}
							else
							{
								bool flag5 = releaseType == ReleaseTypes.Beta;
								if (flag5)
								{
									result = (this.BetaNumber > int.Parse("0"));
								}
								else
								{
									bool isHotfix = this.IsHotfix;
									bool isHotfix2 = this.IsHotfix;
									result = (isHotfix2 && this.HotfixNumber > int.Parse("3"));
								}
							}
						}
					}
				}
			}
			catch (System.Exception ex)
			{
				Logger.Error("Update check failed: " + ex.Message, "Error", false, true);
				result = false;
			}
			return result;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000AACC File Offset: 0x00008CCC
		internal IEnumerator CoDownload()
		{
			yield break;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000AADC File Offset: 0x00008CDC
		public override string ToString()
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
			defaultInterpolatedStringHandler.AppendFormatted(this.Version);
			defaultInterpolatedStringHandler.AppendLiteral(":");
			defaultInterpolatedStringHandler.AppendFormatted<int>(this.ReleaseType);
			defaultInterpolatedStringHandler.AppendLiteral(":");
			defaultInterpolatedStringHandler.AppendFormatted<int>(this.BetaNumber);
			defaultInterpolatedStringHandler.AppendLiteral(":");
			defaultInterpolatedStringHandler.AppendFormatted<int>(this.HotfixNumber);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}
}
