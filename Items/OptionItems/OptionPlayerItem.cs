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
	// Token: 0x020000B4 RID: 180
	
	
	internal class OptionPlayerItem : OptionItem<int>
	{
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060003BE RID: 958 RVA: 0x00017EC8 File Offset: 0x000160C8
		internal override bool ShowChildren
		{
			get
			{
				return base.ShowChildren && base.Value > this.Min;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00017EF4 File Offset: 0x000160F4
		private int Max
		{
			get
			{
				return BAUPlugin.AllPlayerControls.Count - 1;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x00017F14 File Offset: 0x00016114
		private int Min
		{
			get
			{
				bool flag = !this.CanBeRandom;
				int result;
				if (flag)
				{
					result = 0;
				}
				else
				{
					result = -1;
				}
				return result;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x00017F39 File Offset: 0x00016139
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x00017F41 File Offset: 0x00016141
		protected bool CanBeRandom { get; set; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x00017F4C File Offset: 0x0001614C
		internal override bool CanLoad
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00017F60 File Offset: 0x00016160
		internal static OptionPlayerItem Create(int id, OptionTab tab, string tranStr, OptionItem parent = null, bool canBeRandom = true)
		{
			OptionPlayerItem optionPlayerItem = OptionPlayerItem.optionPlayerItems.FirstOrDefault((OptionPlayerItem opt) => opt.Id == id);
			bool flag = optionPlayerItem != null;
			OptionPlayerItem result;
			if (flag)
			{
				optionPlayerItem.CreateBehavior();
				result = optionPlayerItem;
			}
			else
			{
				OptionPlayerItem optionPlayerItem2 = new OptionPlayerItem();
				OptionPlayerItem.optionPlayerItems.Add(optionPlayerItem2);
				optionPlayerItem2.Value = (canBeRandom ? -1 : 0);
				optionPlayerItem2._id = new int?(id);
				optionPlayerItem2.Tab = tab;
				optionPlayerItem2.Translation = tranStr;
				optionPlayerItem2.CanBeRandom = canBeRandom;
				bool flag2 = parent != null;
				if (flag2)
				{
					optionPlayerItem2.Parent = parent;
					parent.Children.Add(optionPlayerItem2);
				}
				optionPlayerItem2.CreateBehavior();
				result = optionPlayerItem2;
			}
			return result;
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00018022 File Offset: 0x00016222
		internal override void Save()
		{
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00018028 File Offset: 0x00016228
		protected override void CreateBehavior()
		{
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

		// Token: 0x060003C7 RID: 967 RVA: 0x000180F0 File Offset: 0x000162F0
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

		// Token: 0x060003C8 RID: 968 RVA: 0x000181A8 File Offset: 0x000163A8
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
			num2 += num;
			this.SetValue(num2);
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00018214 File Offset: 0x00016414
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
			num2 -= num;
			this.SetValue(num2);
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00018280 File Offset: 0x00016480
		internal override void SetValue(int newValue)
		{
			newValue = Math.Clamp(newValue, this.Min, this.Max);
			base.SetValue(newValue);
		}

		// Token: 0x060003CB RID: 971 RVA: 0x000182A0 File Offset: 0x000164A0
		internal static void ResetAllValues()
		{
			foreach (OptionPlayerItem optionPlayerItem in OptionPlayerItem.optionPlayerItems)
			{
				optionPlayerItem.ResetValue();
			}
		}

		// Token: 0x060003CC RID: 972 RVA: 0x000182F8 File Offset: 0x000164F8
		internal static void UpdateAllValues()
		{
			foreach (OptionPlayerItem optionPlayerItem in OptionPlayerItem.optionPlayerItems)
			{
				optionPlayerItem.UpdateValue();
			}
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00018350 File Offset: 0x00016550
		internal void UpdateValue()
		{
			base.Value = Math.Clamp(base.Value, this.Min, this.Max);
			this.UpdateVisuals(true);
		}

		// Token: 0x060003CE RID: 974 RVA: 0x00018379 File Offset: 0x00016579
		internal void ResetValue()
		{
			base.Value = this.Min;
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0001838C File Offset: 0x0001658C
		internal override void UpdateVisuals(bool updateTabVisuals = true)
		{
			bool flag = !GameSettingMenu.Instance;
			if (!flag)
			{
				NumberOption numberOption = base.Option as NumberOption;
				bool flag2 = numberOption != null;
				if (flag2)
				{
					numberOption.PlusBtn.SetInteractable(false);
					numberOption.MinusBtn.SetInteractable(false);
					bool flag3 = base.Value < this.Max;
					if (flag3)
					{
						numberOption.PlusBtn.SetInteractable(true);
					}
					bool flag4 = base.Value > this.Min;
					if (flag4)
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
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0001846C File Offset: 0x0001666C
		internal override string ValueAsString()
		{
			bool flag = base.Value == -1;
			string result;
			if (flag)
			{
				result = Translator.GetString("2741", null, false, true, false).ToColor(Color.gray);
			}
			else
			{
				PlayerControl playerControl = Utils.PlayerFromPlayerId(base.Value);
				bool flag2 = playerControl != null;
				if (flag2)
				{
					result = (playerControl.GetPlayerNameAndColor() ?? "");
				}
				else
				{
					result = "???";
				}
			}
			return result;
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x000184D8 File Offset: 0x000166D8
		internal override int GetInt()
		{
			return this.GetValue();
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x000184F0 File Offset: 0x000166F0
		internal override float GetFloat()
		{
			return (float)this.GetValue();
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0001850C File Offset: 0x0001670C
		internal override bool Is(int @int)
		{
			return @int == this.GetInt();
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00018528 File Offset: 0x00016728
		internal override bool Is(float @float)
		{
			return @float == this.GetFloat();
		}

		// Token: 0x04000140 RID: 320
		private static List<OptionPlayerItem> optionPlayerItems = new List<OptionPlayerItem>();
	}
}
