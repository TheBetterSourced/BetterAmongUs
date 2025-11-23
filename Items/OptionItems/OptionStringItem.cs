using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Modules;
using UnityEngine;
using UnityEngine.UI;

namespace BetterAmongUs.Items.OptionItems
{
	// Token: 0x020000B5 RID: 181
	
	
	internal class OptionStringItem : OptionItem<int>
	{
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x0001856C File Offset: 0x0001676C
		// (set) Token: 0x060003DA RID: 986 RVA: 0x00018574 File Offset: 0x00016774
		protected IntRange Range { get; set; } = new IntRange();

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060003DB RID: 987 RVA: 0x0001857D File Offset: 0x0001677D
		// (set) Token: 0x060003DC RID: 988 RVA: 0x00018585 File Offset: 0x00016785
		protected string[] TranslatorStrings { get; set; } = Array.Empty<string>();

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060003DD RID: 989 RVA: 0x0001858E File Offset: 0x0001678E
		// (set) Token: 0x060003DE RID: 990 RVA: 0x00018596 File Offset: 0x00016796
		protected bool CanBeRandom { get; set; }

		// Token: 0x060003DF RID: 991 RVA: 0x000185A0 File Offset: 0x000167A0
		internal static OptionStringItem Create(int id, OptionTab tab, string tranStr, string[] tranStrings, int defaultValue, OptionItem parent = null, bool canBeRandom = false)
		{
			bool flag = tranStrings.Length < 2;
			if (flag)
			{
				throw new ArgumentException("tranStrings must have more then 1 string!");
			}
			OptionStringItem optionStringItem = OptionItem.GetOptionById(id) as OptionStringItem;
			bool flag2 = optionStringItem != null;
			OptionStringItem result;
			if (flag2)
			{
				optionStringItem.CreateBehavior();
				result = optionStringItem;
			}
			else
			{
				bool flag3 = defaultValue < 0;
				if (flag3)
				{
					canBeRandom = true;
				}
				OptionStringItem optionStringItem2 = new OptionStringItem();
				OptionItem.AllTBROptions.Add(optionStringItem2);
				optionStringItem2._id = new int?(id);
				optionStringItem2.Tab = tab;
				optionStringItem2.Translation = tranStr;
				optionStringItem2.TranslatorStrings = tranStrings;
				optionStringItem2.Range = new IntRange(0, tranStrings.Length - 1);
				optionStringItem2.DefaultValue = ((!canBeRandom) ? defaultValue : (defaultValue + 1));
				optionStringItem2.CanBeRandom = canBeRandom;
				bool flag4 = canBeRandom;
				if (flag4)
				{
					List<string> list = optionStringItem2.TranslatorStrings.ToList<string>();
					list.Insert(0, "Option.RandomWithColor");
					optionStringItem2.TranslatorStrings = list.ToArray();
					optionStringItem2.Range = new IntRange(0, list.Count - 1);
				}
				bool flag5 = parent != null;
				if (flag5)
				{
					optionStringItem2.Parent = parent;
					parent.Children.Add(optionStringItem2);
				}
				optionStringItem2.CreateBehavior();
				result = optionStringItem2;
			}
			return result;
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x000186D8 File Offset: 0x000168D8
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

		// Token: 0x060003E1 RID: 993 RVA: 0x000187A8 File Offset: 0x000169A8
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

		// Token: 0x060003E2 RID: 994 RVA: 0x0001885E File Offset: 0x00016A5E
		protected virtual void Increase()
		{
			this.SetValue(base.Value + 1);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00018870 File Offset: 0x00016A70
		private protected virtual void Decrease()
		{
			this.SetValue(base.Value - 1);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00018882 File Offset: 0x00016A82
		internal override void SetValue(int newValue)
		{
			newValue = Math.Clamp(newValue, this.Range.min, this.Range.max);
			base.SetValue(newValue);
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x000188AC File Offset: 0x00016AAC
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
				numberOption.ValueText.text = (this.ValueAsString() ?? "");
			}
			if (updateTabVisuals)
			{
				base.Tab.UpdateVisuals();
			}
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0001896C File Offset: 0x00016B6C
		internal override string ValueAsString()
		{
			return Translator.GetString(this.TranslatorStrings[base.Value], null, false, false, false);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00018994 File Offset: 0x00016B94
		internal override int GetStringValue()
		{
			int value = this.GetValue();
			bool flag = !this.CanBeRandom;
			int result;
			if (flag)
			{
				result = value;
			}
			else
			{
				bool flag2 = value == 0;
				if (flag2)
				{
					result = this.TranslatorStrings.Skip(1).RandomIndex<string>().Item2;
				}
				else
				{
					result = value - 1;
				}
			}
			return result;
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x000189E4 File Offset: 0x00016BE4
		internal override bool Is(string @string)
		{
			return this.TranslatorStrings[base.Value] == @string || this.ValueAsString() == @string;
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00018A1C File Offset: 0x00016C1C
		internal override bool Is(int @int)
		{
			bool canBeRandom = this.CanBeRandom;
			bool result;
			if (canBeRandom)
			{
				result = (base.Value == @int - 1);
			}
			else
			{
				result = (base.Value == @int);
			}
			return result;
		}
	}
}
