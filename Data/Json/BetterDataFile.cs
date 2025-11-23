using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using BetterAmongUs.Items.Structs;

namespace BetterAmongUs.Data.Json
{
	// Token: 0x020000DE RID: 222
	
	
	internal sealed class BetterDataFile : AbstractJsonFile
	{
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x0001E678 File Offset: 0x0001C878
		internal override string FilePath
		{
			get
			{
				return BetterDataManager.dataPath;
			}
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0001E690 File Offset: 0x0001C890
		protected override bool Load()
		{
			bool flag = base.Load();
			bool flag2 = flag;
			if (flag2)
			{
				this.SelectedOutfitPreset = Math.Clamp(this.SelectedOutfitPreset, 0, 5);
				HashSet<UserInfo> hashSet = new HashSet<UserInfo>();
				foreach (UserInfo item in this.CheatData)
				{
					hashSet.Add(item);
				}
				foreach (UserInfo item2 in this.SickoData)
				{
					hashSet.Add(item2);
				}
				foreach (UserInfo item3 in this.AUMData)
				{
					hashSet.Add(item3);
				}
				foreach (UserInfo item4 in this.KNData)
				{
					hashSet.Add(item4);
				}
				this.AllCheatData = hashSet;
			}
			return flag;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0001E804 File Offset: 0x0001CA04
		internal override bool Save()
		{
			HashSet<UserInfo> hashSet = new HashSet<UserInfo>();
			foreach (UserInfo item in this.CheatData)
			{
				hashSet.Add(item);
			}
			foreach (UserInfo item2 in this.SickoData)
			{
				hashSet.Add(item2);
			}
			foreach (UserInfo item3 in this.AUMData)
			{
				hashSet.Add(item3);
			}
			foreach (UserInfo item4 in this.KNData)
			{
				hashSet.Add(item4);
			}
			this.AllCheatData = hashSet;
			return base.Save();
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0001E954 File Offset: 0x0001CB54
		internal bool CheckPlayerData(NetworkedPlayerInfo data)
		{
			return this.CheckPlayerDataWithReason(data).check;
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0001E974 File Offset: 0x0001CB74
		internal (bool check, string reason) CheckPlayerDataWithReason(NetworkedPlayerInfo data)
		{
			foreach (UserInfo userInfo in this.AllCheatData)
			{
				ValueTuple<bool, string> valueTuple = userInfo.CheckPlayerDataWithReason(data);
				bool item = valueTuple.Item1;
				string item2 = valueTuple.Item2;
				bool flag = item;
				if (flag)
				{
					return new ValueTuple<bool, string>(true, item2);
				}
			}
			return new ValueTuple<bool, string>(false, "");
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x0001EA04 File Offset: 0x0001CC04
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x0001EA0C File Offset: 0x0001CC0C
		internal HashSet<UserInfo> AllCheatData { get; set; } = new HashSet<UserInfo>();

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x0001EA15 File Offset: 0x0001CC15
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x0001EA1D File Offset: 0x0001CC1D
		[JsonPropertyName("selectedOutfitPreset")]
		public int SelectedOutfitPreset { get; set; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x0001EA26 File Offset: 0x0001CC26
		// (set) Token: 0x06000526 RID: 1318 RVA: 0x0001EA2E File Offset: 0x0001CC2E
		[JsonPropertyName("outfitData")]
		public HashSet<OutfitData> OutfitData { get; set; } = new HashSet<OutfitData>
		{
			new OutfitData(),
			new OutfitData(),
			new OutfitData(),
			new OutfitData(),
			new OutfitData(),
			new OutfitData()
		};

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x0001EA37 File Offset: 0x0001CC37
		// (set) Token: 0x06000528 RID: 1320 RVA: 0x0001EA3F File Offset: 0x0001CC3F
		[JsonPropertyName("cheatData")]
		public HashSet<UserInfo> CheatData { get; set; } = new HashSet<UserInfo>();

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x0001EA48 File Offset: 0x0001CC48
		// (set) Token: 0x0600052A RID: 1322 RVA: 0x0001EA50 File Offset: 0x0001CC50
		[JsonPropertyName("sickoData")]
		public HashSet<UserInfo> SickoData { get; set; } = new HashSet<UserInfo>();

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x0001EA59 File Offset: 0x0001CC59
		// (set) Token: 0x0600052C RID: 1324 RVA: 0x0001EA61 File Offset: 0x0001CC61
		[JsonPropertyName("aumData")]
		public HashSet<UserInfo> AUMData { get; set; } = new HashSet<UserInfo>();

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x0001EA6A File Offset: 0x0001CC6A
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x0001EA72 File Offset: 0x0001CC72
		[JsonPropertyName("knData")]
		public HashSet<UserInfo> KNData { get; set; } = new HashSet<UserInfo>();
	}
}
