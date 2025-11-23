using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BetterAmongUs.Items.OptionItems.NoneOption
{
	// Token: 0x020000B8 RID: 184
	internal class OptionHeaderItem : OptionItem
	{
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x000192B4 File Offset: 0x000174B4
		internal override bool CanLoad
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x000192C8 File Offset: 0x000174C8
		internal override bool IsOption
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x000192DB File Offset: 0x000174DB
		// (set) Token: 0x0600040F RID: 1039 RVA: 0x000192E3 File Offset: 0x000174E3
		internal (float top, float bottom) Distance { get; set; }

		// Token: 0x06000410 RID: 1040 RVA: 0x000192EC File Offset: 0x000174EC
		
		internal static OptionHeaderItem Create(OptionTab tab, string tranStr, float topDistance = 0.35f, float bottomDistance = 0.8f)
		{
			OptionHeaderItem optionHeaderItem = new OptionHeaderItem();
			optionHeaderItem.Translation = tranStr;
			optionHeaderItem.Tab = tab;
			optionHeaderItem.Distance = new ValueTuple<float, float>(topDistance, bottomDistance);
			optionHeaderItem.CreateBehavior();
			return optionHeaderItem;
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0001932C File Offset: 0x0001752C
		protected void CreateBehavior()
		{
			bool flag = !GameSettingMenu.Instance;
			if (!flag)
			{
				OptionItem.AllTBROptionsTemp.Add(this);
				this.categoryHeaderMasked = UnityEngine.Object.Instantiate<CategoryHeaderMasked>(base.Tab.AUTab.categoryHeaderOrigin, base.Tab.AUTab.settingsContainer);
				base.Obj = this.categoryHeaderMasked.gameObject;
				this.categoryHeaderMasked.transform.localScale = Vector3.one * 0.63f;
				this.categoryHeaderMasked.transform.localPosition = new Vector3(-0.903f, 2f, -2f);
				this.categoryHeaderMasked.Title.text = base.Name;
				this.categoryHeaderMasked.Title.outlineColor = Color.black;
				this.categoryHeaderMasked.Title.outlineWidth = 0.2f;
				this.categoryHeaderMasked.Title.fontSizeMax = 5f;
				this.categoryHeaderMasked.Background.material.SetInt(PlayerMaterial.MaskLayer, OptionItem.MaskLayer);
				bool flag2 = this.categoryHeaderMasked.Divider != null;
				if (flag2)
				{
					this.categoryHeaderMasked.Divider.material.SetInt(PlayerMaterial.MaskLayer, OptionItem.MaskLayer);
				}
				this.categoryHeaderMasked.Title.fontMaterial.SetFloat("_StencilComp", 3f);
				this.categoryHeaderMasked.Title.fontMaterial.SetFloat("_Stencil", (float)OptionItem.MaskLayer);
				base.Tab.Children.Add(this);
			}
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x000194E8 File Offset: 0x000176E8
		internal override void UpdateVisuals(bool updateTabVisuals = true)
		{
			bool flag = this.categoryHeaderMasked != null;
			if (flag)
			{
				this.categoryHeaderMasked.Title.text = base.Name;
			}
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0001951F File Offset: 0x0001771F
		
		internal override string ValueAsString()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400014E RID: 334
		
		private CategoryHeaderMasked categoryHeaderMasked;
	}
}
