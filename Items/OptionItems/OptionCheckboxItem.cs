using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using UnityEngine;
using UnityEngine.UI;

namespace BetterAmongUs.Items.OptionItems
{
	// Token: 0x020000AE RID: 174
	
	
	internal class OptionCheckboxItem : OptionItem<bool>
	{
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000338 RID: 824 RVA: 0x00015DF8 File Offset: 0x00013FF8
		internal override bool ShowChildren
		{
			get
			{
				return base.ShowChildren && base.Value;
			}
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00015E1C File Offset: 0x0001401C
		internal static OptionCheckboxItem Create(int id, OptionTab tab, string tranStr, bool defaultValue, OptionItem parent = null)
		{
			OptionCheckboxItem optionCheckboxItem = OptionItem.GetOptionById(id) as OptionCheckboxItem;
			bool flag = optionCheckboxItem != null;
			OptionCheckboxItem result;
			if (flag)
			{
				optionCheckboxItem.CreateBehavior();
				result = optionCheckboxItem;
			}
			else
			{
				OptionCheckboxItem optionCheckboxItem2 = new OptionCheckboxItem();
				OptionItem.AllTBROptions.Add(optionCheckboxItem2);
				optionCheckboxItem2._id = new int?(id);
				optionCheckboxItem2.Tab = tab;
				optionCheckboxItem2.Translation = tranStr;
				optionCheckboxItem2.DefaultValue = defaultValue;
				bool flag2 = parent != null;
				if (flag2)
				{
					optionCheckboxItem2.Parent = parent;
					parent.Children.Add(optionCheckboxItem2);
				}
				optionCheckboxItem2.CreateBehavior();
				result = optionCheckboxItem2;
			}
			return result;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00015EB4 File Offset: 0x000140B4
		protected override void CreateBehavior()
		{
			this.TryLoad(false);
			bool flag = !GameSettingMenu.Instance;
			if (!flag)
			{
				OptionItem.AllTBROptionsTemp.Add(this);
				ToggleOption toggleOption = UnityEngine.Object.Instantiate<ToggleOption>(base.Tab.AUTab.checkboxOrigin, base.Tab.AUTab.settingsContainer);
				base.Option = toggleOption;
				base.Obj = base.Option.gameObject;
				base.Option.enabled = false;
				base.Tab.Children.Add(this);
				base.TitleTMP = toggleOption.TitleText;
				base.SetupText(toggleOption.TitleText);
				this.SetupOptionBehavior();
				base.SetOptionVisuals();
			}
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00015F74 File Offset: 0x00014174
		protected override void SetupOptionBehavior()
		{
			ToggleOption toggleOption = base.Option as ToggleOption;
			bool flag = toggleOption != null;
			if (flag)
			{
				base.SetupAUOption(base.Option);
				toggleOption.DestroyTextTranslators();
				toggleOption.TitleText.text = base.Name;
				PassiveButton passiveButton = toggleOption.buttons[0];
				passiveButton.OnClick = new Button.ButtonClickedEvent();
				passiveButton.OnClick.AddListener((UnityEngine.Events.UnityAction)delegate()
				{
					this.SetValue(!base.Value);
				});
			}
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00015FF8 File Offset: 0x000141F8
		internal override void UpdateVisuals(bool updateTabVisuals = true)
		{
			ToggleOption toggleOption = base.Option as ToggleOption;
			bool flag = toggleOption != null;
			if (flag)
			{
				toggleOption.CheckMark.enabled = base.Value;
			}
			if (updateTabVisuals)
			{
				base.Tab.UpdateVisuals();
			}
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00016044 File Offset: 0x00014244
		internal override string ValueAsString()
		{
			Color color = base.Value ? Color.green : Color.red;
			string value = base.Value ? "On" : "Off";
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
			defaultInterpolatedStringHandler.AppendLiteral("<color=");
			defaultInterpolatedStringHandler.AppendFormatted(color.ColorToHex());
			defaultInterpolatedStringHandler.AppendLiteral(">");
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral("</color>");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		// Token: 0x0600033E RID: 830 RVA: 0x000160D0 File Offset: 0x000142D0
		internal override bool GetBool()
		{
			return this.GetValue();
		}

		// Token: 0x0600033F RID: 831 RVA: 0x000160E8 File Offset: 0x000142E8
		internal override bool Is(bool @bool)
		{
			return @bool == this.GetBool();
		}
	}
}
