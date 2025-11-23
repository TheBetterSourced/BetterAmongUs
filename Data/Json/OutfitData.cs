using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AmongUs.Data;

namespace BetterAmongUs.Data.Json
{
	// Token: 0x020000E0 RID: 224
	
	
	[Serializable]
	internal class OutfitData
	{
		// Token: 0x06000537 RID: 1335 RVA: 0x0001F07C File Offset: 0x0001D27C
		internal static OutfitData GetOutfitData()
		{
			return BetterDataManager.BetterDataFile.OutfitData.ElementAt(BetterDataManager.BetterDataFile.SelectedOutfitPreset);
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0001F0A8 File Offset: 0x0001D2A8
		internal static OutfitData GetOutfitData(int index)
		{
			return BetterDataManager.BetterDataFile.OutfitData.ElementAt(index);
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0001F0CC File Offset: 0x0001D2CC
		internal static void Init()
		{
			OutfitData.FindPreset();
			Action action = delegate()
			{
				bool flag = OutfitData.ignoreChange;
				if (!flag)
				{
					OutfitData.GetOutfitData().LoadToData();
					BetterDataManager.BetterDataFile.Save();
				}
			};
			DataManager.Player.Customization.OnHatChanged += action;
			DataManager.Player.Customization.OnPetChanged += action;
			DataManager.Player.Customization.OnSkinChanged += action;
			DataManager.Player.Customization.OnVisorChanged += action;
			DataManager.Player.Customization.OnNamePlateChanged += action;
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0001F1A8 File Offset: 0x0001D3A8
		internal static void FindPreset()
		{
			HashSet<OutfitData> outfitData = BetterDataManager.BetterDataFile.OutfitData;
			int num = 0;
			foreach (OutfitData outfitData2 in outfitData)
			{
				bool flag = outfitData2.HatId == DataManager.Player.Customization.Hat && outfitData2.PetId == DataManager.Player.Customization.Pet && outfitData2.SkinId == DataManager.Player.Customization.Skin && outfitData2.VisorId == DataManager.Player.Customization.Visor && outfitData2.NamePlateId == DataManager.Player.Customization.NamePlate;
				if (flag)
				{
					BetterDataManager.BetterDataFile.SelectedOutfitPreset = num;
					BetterDataManager.BetterDataFile.Save();
					return;
				}
				num++;
			}
			BetterDataManager.BetterDataFile.SelectedOutfitPreset = 0;
			BetterDataManager.BetterDataFile.Save();
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0001F2D0 File Offset: 0x0001D4D0
		private void Validate()
		{
			bool flag = !DestroyableSingleton<HatManager>.Instance.GetUnlockedHats().Any((HatData item) => item.ProductId == this.HatId);
			if (flag)
			{
				this.HatId = HatData.EmptyId;
			}
			bool flag2 = !DestroyableSingleton<HatManager>.Instance.GetUnlockedPets().Any((PetData item) => item.ProductId == this.PetId);
			if (flag2)
			{
				this.PetId = PetData.EmptyId;
			}
			bool flag3 = !DestroyableSingleton<HatManager>.Instance.GetUnlockedSkins().Any((SkinData item) => item.ProductId == this.SkinId);
			if (flag3)
			{
				this.SkinId = SkinData.EmptyId;
			}
			bool flag4 = !DestroyableSingleton<HatManager>.Instance.GetUnlockedVisors().Any((VisorData item) => item.ProductId == this.VisorId);
			if (flag4)
			{
				this.VisorId = VisorData.EmptyId;
			}
			bool flag5 = !DestroyableSingleton<HatManager>.Instance.GetUnlockedNamePlates().Any((NamePlateData item) => item.ProductId == this.NamePlateId);
			if (flag5)
			{
				this.NamePlateId = NamePlateData.EmptyId;
			}
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0001F3CC File Offset: 0x0001D5CC
		internal void Load(Action callback)
		{
			this.Validate();
			OutfitData.ignoreChange = true;
			DataManager.Player.Customization.Hat = this.HatId;
			DataManager.Player.Customization.Pet = this.PetId;
			DataManager.Player.Customization.Skin = this.SkinId;
			DataManager.Player.Customization.Visor = this.VisorId;
			DataManager.Player.Customization.NamePlate = this.NamePlateId;
			OutfitData.ignoreChange = false;
			callback();
			BetterDataManager.BetterDataFile.Save();
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0001F470 File Offset: 0x0001D670
		internal void LoadToData()
		{
			this.HatId = DataManager.Player.Customization.Hat;
			this.PetId = DataManager.Player.Customization.Pet;
			this.SkinId = DataManager.Player.Customization.Skin;
			this.VisorId = DataManager.Player.Customization.Visor;
			this.NamePlateId = DataManager.Player.Customization.NamePlate;
		}

		// Token: 0x04000191 RID: 401
		public string HatId = HatData.EmptyId;

		// Token: 0x04000192 RID: 402
		public string PetId = PetData.EmptyId;

		// Token: 0x04000193 RID: 403
		public string SkinId = SkinData.EmptyId;

		// Token: 0x04000194 RID: 404
		public string VisorId = VisorData.EmptyId;

		// Token: 0x04000195 RID: 405
		public string NamePlateId = NamePlateData.EmptyId;

		// Token: 0x04000196 RID: 406
		private static bool ignoreChange;
	}
}
