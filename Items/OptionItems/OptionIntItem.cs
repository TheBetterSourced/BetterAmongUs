using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using UnityEngine;
using UnityEngine.UI;

namespace BetterAmongUs.Items.OptionItems
{
	// Token: 0x020000B0 RID: 176
	
	
	internal class OptionIntItem : OptionItem<int>
	{
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000359 RID: 857 RVA: 0x000166BC File Offset: 0x000148BC
		internal override bool ShowChildren
		{
			get
			{
				return base.ShowChildren && base.Value > 0;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600035A RID: 858 RVA: 0x000166E2 File Offset: 0x000148E2
		// (set) Token: 0x0600035B RID: 859 RVA: 0x000166EA File Offset: 0x000148EA
		protected IntRange Range { get; set; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600035C RID: 860 RVA: 0x000166F3 File Offset: 0x000148F3
		// (set) Token: 0x0600035D RID: 861 RVA: 0x000166FB File Offset: 0x000148FB
		protected int Increment { get; set; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00016704 File Offset: 0x00014904
		// (set) Token: 0x0600035F RID: 863 RVA: 0x0001670C File Offset: 0x0001490C
		protected bool CanBeInfinite { get; set; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00016715 File Offset: 0x00014915
		// (set) Token: 0x06000361 RID: 865 RVA: 0x0001671D File Offset: 0x0001491D
		protected ValueTuple<string, string> Fixs { get; set; }

		// Token: 0x06000362 RID: 866 RVA: 0x00016728 File Offset: 0x00014928
		internal static OptionIntItem Create(int id, OptionTab tab, string tranStr,  ValueTuple<int, int, int> Min_Max_Increment, int defaultValue, ValueTuple<string, string> Prefix_Postfix = default(ValueTuple<string, string>), OptionItem parent = null, bool canBeInfinite = false)
		{
			OptionIntItem optionIntItem = OptionItem.GetOptionById(id) as OptionIntItem;
			bool flag = optionIntItem != null;
			OptionIntItem result;
			if (flag)
			{
				optionIntItem.CreateBehavior();
				result = optionIntItem;
			}
			else
			{
				OptionIntItem optionIntItem2 = new OptionIntItem();
				OptionItem.AllTBROptions.Add(optionIntItem2);
				optionIntItem2._id = new int?(id);
				optionIntItem2.Tab = tab;
				optionIntItem2.Translation = tranStr;
				optionIntItem2.Increment = Min_Max_Increment.Item3;
				optionIntItem2.CanBeInfinite = canBeInfinite;
				optionIntItem2.Range = new IntRange(Min_Max_Increment.Item1, Min_Max_Increment.Item2);
				optionIntItem2.DefaultValue = defaultValue;
				optionIntItem2.Fixs = Prefix_Postfix;
				bool flag2 = parent != null;
				if (flag2)
				{
					optionIntItem2.Parent = parent;
					parent.Children.Add(optionIntItem2);
				}
				optionIntItem2.CreateBehavior();
				result = optionIntItem2;
			}
			return result;
		}

		// Token: 0x06000363 RID: 867 RVA: 0x000167F8 File Offset: 0x000149F8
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

		// Token: 0x06000364 RID: 868 RVA: 0x000168C8 File Offset: 0x00014AC8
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

		// Token: 0x06000365 RID: 869 RVA: 0x00016980 File Offset: 0x00014B80
		private void Increase()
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
			int num2 = base.Value;
			num2 += this.Increment * num;
			this.SetValue(num2);
		}

		// Token: 0x06000366 RID: 870 RVA: 0x000169F4 File Offset: 0x00014BF4
		private void Decrease()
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
			int num2 = base.Value;
			num2 -= this.Increment * num;
			this.SetValue(num2);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00016A67 File Offset: 0x00014C67
		internal override void SetValue(int newValue)
		{
			newValue = Math.Clamp(newValue, this.Range.min, this.Range.max);
			base.SetValue(newValue);
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00016A90 File Offset: 0x00014C90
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

		// Token: 0x06000369 RID: 873 RVA: 0x00016B60 File Offset: 0x00014D60
		internal override string ValueAsString()
		{
			bool flag = this.CanBeInfinite && base.Value <= 0;
			string result;
			if (flag)
			{
				result = "<b>∞</b>";
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 3);
				defaultInterpolatedStringHandler.AppendFormatted(this.Fixs.Item1);
				defaultInterpolatedStringHandler.AppendFormatted<int>(base.Value);
				defaultInterpolatedStringHandler.AppendFormatted(this.Fixs.Item2);
				result = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			return result;
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00016BDC File Offset: 0x00014DDC
		internal override int GetInt()
		{
			return this.GetValue();
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00016BF4 File Offset: 0x00014DF4
		internal override float GetFloat()
		{
			return (float)this.GetValue();
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00016C10 File Offset: 0x00014E10
		internal override bool Is(int @int)
		{
			return @int == this.GetInt();
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00016C2C File Offset: 0x00014E2C
		internal override bool Is(float @float)
		{
			return @float == this.GetFloat();
		}
	}
}
