using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using TMPro;
using UnityEngine;

namespace BetterAmongUs.Items.OptionItems.NoneOption
{
	// Token: 0x020000B9 RID: 185
	internal class OptionTitleItem : OptionItem
	{
		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x00019530 File Offset: 0x00017730
		internal override bool CanLoad
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x00019543 File Offset: 0x00017743
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x0001954B File Offset: 0x0001774B
		internal (float top, float bottom) Distance { get; set; }

		// Token: 0x06000418 RID: 1048 RVA: 0x00019554 File Offset: 0x00017754
		
		internal static OptionTitleItem Create(OptionTab tab, string tranStr, float topDistance = 0.15f, float bottomDistance = 0.5f)
		{
			OptionTitleItem optionTitleItem = new OptionTitleItem();
			optionTitleItem.Translation = tranStr;
			optionTitleItem.Tab = tab;
			optionTitleItem.Distance = new ValueTuple<float, float>(topDistance, bottomDistance);
			optionTitleItem.CreateBehavior();
			return optionTitleItem;
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00019594 File Offset: 0x00017794
		protected void CreateBehavior()
		{
			bool flag = !GameSettingMenu.Instance;
			if (!flag)
			{
				OptionItem.AllTBROptionsTemp.Add(this);
				this.optionBehaviour = UnityEngine.Object.Instantiate<ToggleOption>(base.Tab.AUTab.checkboxOrigin, base.Tab.AUTab.settingsContainer);
				base.Obj = this.optionBehaviour.gameObject;
				this.optionBehaviour.transform.localPosition = new Vector3(0.952f, 2f, -2f);
				base.SetupAUOption(this.optionBehaviour);
				this.optionBehaviour.CheckMark.transform.parent.gameObject.DestroyObj();
				this.optionBehaviour.GetComponent<ToggleOption>().DestroyMono();
				this.optionBehaviour.TitleText.DestroyTextTranslators();
				this.optionBehaviour.TitleText.text = base.Name;
				this.optionBehaviour.TitleText.alignment = (TextAlignmentOptions)514;
				this.optionBehaviour.TitleText.outlineColor = Color.black;
				this.optionBehaviour.TitleText.outlineWidth = 0.2f;
				this.optionBehaviour.TitleText.transform.localPosition += new Vector3(0f, 0.05f, 0f);
				this.optionBehaviour.LabelBackground.color = new Color(0.6f, 0.6f, 0.6f, 1f);
				GameObjectExtensions.SetLocalZ(this.optionBehaviour.LabelBackground.transform, 1f);
				this.optionBehaviour.LabelBackground.transform.localScale = new Vector3(1.6f, 1f);
				GameObjectExtensions.SetLocalX(this.optionBehaviour.LabelBackground.transform, -2.4f);
				this.optionBehaviour.TitleText.enableAutoSizing = false;
				GameObjectExtensions.SetLocalX(this.optionBehaviour.TitleText.transform, -2.4f);
				this.optionBehaviour.TitleText.alignment = (TextAlignmentOptions)514;
				this.optionBehaviour.TitleText.enableWordWrapping = false;
				this.optionBehaviour.TitleText.fontSize = 3.5f;
				base.Tab.Children.Add(this);
			}
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0001980C File Offset: 0x00017A0C
		internal override void UpdateVisuals(bool updateTabVisuals = true)
		{
			bool flag = this.optionBehaviour != null;
			if (flag)
			{
				this.optionBehaviour.TitleText.text = base.Name;
			}
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00019843 File Offset: 0x00017A43
		
		internal override string ValueAsString()
		{
			throw new NotImplementedException();
		}

		// Token: 0x04000150 RID: 336
		
		private ToggleOption optionBehaviour;
	}
}
