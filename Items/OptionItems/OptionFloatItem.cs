using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using UnityEngine;
using UnityEngine.UI;

namespace BetterAmongUs.Items.OptionItems
{
	// Token: 0x020000AF RID: 175
	
	
	internal class OptionFloatItem : OptionItem<float>
	{
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000342 RID: 834 RVA: 0x00016120 File Offset: 0x00014320
		internal override bool ShowChildren
		{
			get
			{
				return base.ShowChildren && base.Value > 0f;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000343 RID: 835 RVA: 0x0001614A File Offset: 0x0001434A
		// (set) Token: 0x06000344 RID: 836 RVA: 0x00016152 File Offset: 0x00014352
		protected FloatRange Range { get; set; }

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000345 RID: 837 RVA: 0x0001615B File Offset: 0x0001435B
		// (set) Token: 0x06000346 RID: 838 RVA: 0x00016163 File Offset: 0x00014363
		protected float Increment { get; set; }

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000347 RID: 839 RVA: 0x0001616C File Offset: 0x0001436C
		// (set) Token: 0x06000348 RID: 840 RVA: 0x00016174 File Offset: 0x00014374
		protected bool CanBeInfinite { get; set; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000349 RID: 841 RVA: 0x0001617D File Offset: 0x0001437D
		// (set) Token: 0x0600034A RID: 842 RVA: 0x00016185 File Offset: 0x00014385
		protected ValueTuple<string, string> Fixs { get; set; }

		// Token: 0x0600034B RID: 843 RVA: 0x00016190 File Offset: 0x00014390
		internal static OptionFloatItem Create(int id, OptionTab tab, string tranStr,  ValueTuple<float, float, float> Min_Max_Increment, float defaultValue, ValueTuple<string, string> Prefix_Postfix = default(ValueTuple<string, string>), OptionItem parent = null, bool canBeInfinite = false)
		{
			OptionFloatItem optionFloatItem = OptionItem.GetOptionById(id) as OptionFloatItem;
			bool flag = optionFloatItem != null;
			OptionFloatItem result;
			if (flag)
			{
				optionFloatItem.CreateBehavior();
				result = optionFloatItem;
			}
			else
			{
				OptionFloatItem optionFloatItem2 = new OptionFloatItem();
				OptionItem.AllTBROptions.Add(optionFloatItem2);
				optionFloatItem2._id = new int?(id);
				optionFloatItem2.Tab = tab;
				optionFloatItem2.Translation = tranStr;
				optionFloatItem2.Increment = Min_Max_Increment.Item3;
				optionFloatItem2.CanBeInfinite = canBeInfinite;
				optionFloatItem2.Range = new FloatRange(Min_Max_Increment.Item1, Min_Max_Increment.Item2);
				optionFloatItem2.DefaultValue = defaultValue;
				optionFloatItem2.Fixs = Prefix_Postfix;
				bool flag2 = parent != null;
				if (flag2)
				{
					optionFloatItem2.Parent = parent;
					parent.Children.Add(optionFloatItem2);
				}
				optionFloatItem2.CreateBehavior();
				result = optionFloatItem2;
			}
			return result;
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00016260 File Offset: 0x00014460
		protected override void CreateBehavior()
		{
			this.TryLoad(false);
			bool flag = !GameSettingMenu.Instance;
			if (!flag)
			{
				OptionItem.AllTBROptionsTemp.Add(this);
				NumberOption numberOption = UnityEngine.Object.Instantiate<NumberOption>(base.Tab.AUTab.numberOptionOrigin, base.Tab.AUTab.settingsContainer);
				base.Option = numberOption;
				base.Obj = base.Option.gameObject;
				base.Option.enabled = false;
				base.Tab.Children.Add(this);
				base.TitleTMP = numberOption.TitleText;
				base.ValueTMP = numberOption.ValueText;
				base.SetupText(numberOption.TitleText);
				this.SetupOptionBehavior();
				base.SetOptionVisuals();
			}
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00016330 File Offset: 0x00014530
		protected override void SetupOptionBehavior()
		{
			NumberOption numberOption = base.Option as NumberOption;
			bool flag = numberOption != null;
			if (flag)
			{
				base.SetupAUOption(base.Option);
				numberOption.DestroyTextTranslators();
				numberOption.TitleText.text = base.Name;
				numberOption.PlusBtn.OnClick = new Button.ButtonClickedEvent();
				numberOption.PlusBtn.OnClick.AddListener((UnityEngine.Events.UnityAction)delegate()
				{
					this.Increase();
				});
				numberOption.MinusBtn.OnClick = new Button.ButtonClickedEvent();
				numberOption.MinusBtn.OnClick.AddListener((UnityEngine.Events.UnityAction)delegate()
				{
					this.Decrease();
				});
			}
		}

		// Token: 0x0600034E RID: 846 RVA: 0x000163E8 File Offset: 0x000145E8
		protected void Increase()
		{
			int num = 1;
			bool key = Input.GetKey((KeyCode)304);
			if (key)
			{
				num = 5;
			}
			bool key2 = Input.GetKey((KeyCode)306);
			if (key2)
			{
				num = 10;
			}
			bool flag = Input.GetKey((KeyCode)304) && Input.GetKey((KeyCode)306);
			if (flag)
			{
				num = 25;
			}
			float num2 = base.Value;
			num2 += this.Increment * (float)num;
			this.SetValue(num2);
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0001645C File Offset: 0x0001465C
		protected void Decrease()
		{
			int num = 1;
			bool key = Input.GetKey((KeyCode)304);
			if (key)
			{
				num = 5;
			}
			bool key2 = Input.GetKey((KeyCode)306);
			if (key2)
			{
				num = 10;
			}
			bool flag = Input.GetKey((KeyCode)304) && Input.GetKey((KeyCode)306);
			if (flag)
			{
				num = 25;
			}
			float num2 = base.Value;
			num2 -= this.Increment * (float)num;
			this.SetValue(num2);
		}

		// Token: 0x06000350 RID: 848 RVA: 0x000164D0 File Offset: 0x000146D0
		internal override void SetValue(float newValue)
		{
			newValue = Math.Clamp(newValue, this.Range.min, this.Range.max);
			base.SetValue(newValue);
		}

		// Token: 0x06000351 RID: 849 RVA: 0x000164FC File Offset: 0x000146FC
		internal override void UpdateVisuals(bool updateTabVisuals = true)
		{
			NumberOption numberOption = base.Option as NumberOption;
			bool flag = numberOption != null;
			if (flag)
			{
				numberOption.PlusBtn.SetInteractable(false);
				numberOption.MinusBtn.SetInteractable(false);
				bool flag2 = base.Value < this.Range.max;
				if (flag2)
				{
					numberOption.PlusBtn.SetInteractable(true);
				}
				bool flag3 = base.Value > this.Range.min;
				if (flag3)
				{
					numberOption.MinusBtn.SetInteractable(true);
				}
				numberOption.ValueText.text = this.ValueAsString().Replace("<b>∞</b>", "<b>∞</b>".Size(200f));
			}
			if (updateTabVisuals)
			{
				base.Tab.UpdateVisuals();
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x000165CC File Offset: 0x000147CC
		internal override string ValueAsString()
		{
			bool flag = this.CanBeInfinite && base.Value <= 0f;
			string result;
			if (flag)
			{
				result = "<b>∞</b>";
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 3);
				defaultInterpolatedStringHandler.AppendFormatted(this.Fixs.Item1);
				defaultInterpolatedStringHandler.AppendFormatted<float>(base.Value);
				defaultInterpolatedStringHandler.AppendFormatted(this.Fixs.Item2);
				result = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			return result;
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0001664C File Offset: 0x0001484C
		internal override float GetFloat()
		{
			return this.GetValue();
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00016664 File Offset: 0x00014864
		internal override bool Is(float @float)
		{
			return @float == this.GetFloat();
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00016680 File Offset: 0x00014880
		internal override bool Is(int @int)
		{
			return (float)@int == this.GetFloat();
		}
	}
}
