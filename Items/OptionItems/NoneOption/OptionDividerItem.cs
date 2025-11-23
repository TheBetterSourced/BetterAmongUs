using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using UnityEngine;

namespace BetterAmongUs.Items.OptionItems.NoneOption
{
	// Token: 0x020000B7 RID: 183
	internal class OptionDividerItem : OptionItem
	{
		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x00019158 File Offset: 0x00017358
		internal override bool CanLoad
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x0001916C File Offset: 0x0001736C
		internal override bool IsOption
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x0001917F File Offset: 0x0001737F
		// (set) Token: 0x06000407 RID: 1031 RVA: 0x00019187 File Offset: 0x00017387
		internal (float top, float bottom) Distance { get; set; }

		// Token: 0x06000408 RID: 1032 RVA: 0x00019190 File Offset: 0x00017390
		
		internal static OptionDividerItem Create(OptionTab tab, float topDistance = 0.26f, float bottomDistance = 0.5f)
		{
			OptionDividerItem optionDividerItem = new OptionDividerItem();
			optionDividerItem.Tab = tab;
			optionDividerItem.Distance = new ValueTuple<float, float>(topDistance, bottomDistance);
			optionDividerItem.CreateBehavior();
			return optionDividerItem;
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x000191C8 File Offset: 0x000173C8
		protected void CreateBehavior()
		{
			bool flag = !GameSettingMenu.Instance;
			if (!flag)
			{
				OptionItem.AllTBROptionsTemp.Add(this);
				CategoryHeaderMasked categoryHeaderMasked = UnityEngine.Object.Instantiate<CategoryHeaderMasked>(base.Tab.AUTab.categoryHeaderOrigin, base.Tab.AUTab.settingsContainer);
				base.Obj = categoryHeaderMasked.gameObject;
				categoryHeaderMasked.transform.localScale = Vector3.one * 0.63f;
				categoryHeaderMasked.Background.gameObject.DestroyObj();
				categoryHeaderMasked.Title.DestroyObj();
				bool flag2 = categoryHeaderMasked.Divider != null;
				if (flag2)
				{
					categoryHeaderMasked.Divider.material.SetInt(PlayerMaterial.MaskLayer, OptionItem.MaskLayer);
				}
				base.Tab.Children.Add(this);
			}
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x000192A3 File Offset: 0x000174A3
		
		internal override string ValueAsString()
		{
			throw new NotImplementedException();
		}
	}
}
