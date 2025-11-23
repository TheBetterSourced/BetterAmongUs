using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.OptionItems.NoneOption;
using BetterAmongUs.Modules;
using TMPro;
using UnityEngine;

namespace BetterAmongUs.Items.OptionItems
{
	// Token: 0x020000B6 RID: 182
	
	
	internal class OptionTab
	{
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x00018A83 File Offset: 0x00016C83
		// (set) Token: 0x060003EE RID: 1006 RVA: 0x00018A8B File Offset: 0x00016C8B
		internal int Id { get; private set; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x00018A94 File Offset: 0x00016C94
		internal string Name
		{
			get
			{
				return Translator.GetString(this.TranName, null, false, true, false);
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x00018AB5 File Offset: 0x00016CB5
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x00018ABD File Offset: 0x00016CBD
		internal string TranName { get; private set; }

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00018AC8 File Offset: 0x00016CC8
		internal string Description
		{
			get
			{
				return Translator.GetString(this.TranDescription, null, false, true, false);
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x00018AE9 File Offset: 0x00016CE9
		// (set) Token: 0x060003F4 RID: 1012 RVA: 0x00018AF1 File Offset: 0x00016CF1
		internal string TranDescription { get; private set; }

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00018AFA File Offset: 0x00016CFA
		// (set) Token: 0x060003F6 RID: 1014 RVA: 0x00018B02 File Offset: 0x00016D02
		internal GameOptionsMenu AUTab { get; private set; }

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00018B0B File Offset: 0x00016D0B
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x00018B13 File Offset: 0x00016D13
		internal PassiveButton TabButton { get; private set; }

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x00018B1C File Offset: 0x00016D1C
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x00018B24 File Offset: 0x00016D24
		internal Color Color { get; private set; }

		// Token: 0x060003FB RID: 1019 RVA: 0x00018B30 File Offset: 0x00016D30
		internal static OptionTab Create(int Id, string tranName, string tranDescription, Color Color, bool doNotDestroyMapPicker = false)
		{
			OptionTab tabById = OptionTab.GetTabById(Id);
			bool flag = tabById != null;
			OptionTab result;
			if (flag)
			{
				tabById.Children.Clear();
				tabById.CreateBehavior(doNotDestroyMapPicker);
				result = tabById;
			}
			else
			{
				OptionTab optionTab = new OptionTab
				{
					Id = Id,
					TranName = tranName,
					TranDescription = tranDescription,
					Color = Color
				};
				OptionTab.AllTabs.Add(optionTab);
				optionTab.CreateBehavior(doNotDestroyMapPicker);
				result = optionTab;
			}
			return result;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00018BA8 File Offset: 0x00016DA8
		internal static OptionTab GetTabById(int id)
		{
			return OptionTab.AllTabs.FirstOrDefault((OptionTab tab) => tab.Id == id);
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00018BE0 File Offset: 0x00016DE0
		private void CreateBehavior(bool doNotDestroyMapPicker)
		{
			bool flag = !GameSettingMenu.Instance;
			if (!flag)
			{
				PassiveButton passiveButton = UnityEngine.Object.Instantiate<PassiveButton>(GameSettingMenu.Instance.GameSettingsButton, GameSettingMenu.Instance.GameSettingsButton.transform.parent);
				this.TabButton = passiveButton;
				passiveButton.DestroyTextTranslators();
				TextMeshPro componentInChildren = passiveButton.GetComponentInChildren<TextMeshPro>();
				bool flag2 = componentInChildren != null;
				if (flag2)
				{
					componentInChildren.SetText(this.Name, true);
				}
				passiveButton.gameObject.SetActive(true);
				passiveButton.name = this.Name;
				passiveButton.OnClick.RemoveAllListeners();
				passiveButton.OnMouseOver.RemoveAllListeners();
				Color color = this.Color * 0.5f;
				passiveButton.activeSprites.GetComponent<SpriteRenderer>().color = color * 0.9f;
				passiveButton.inactiveSprites.GetComponent<SpriteRenderer>().color = color * 0.8f;
				passiveButton.selectedSprites.GetComponent<SpriteRenderer>().color = color;
				passiveButton.activeTextColor = this.Color * 0.9f;
				passiveButton.inactiveTextColor = this.Color * 0.8f;
				passiveButton.selectedTextColor = this.Color;
				passiveButton.gameObject.GetComponent<BoxCollider2D>().size = new Vector2(2.5f, 0.6176f);
				passiveButton.OnClick.AddListener((UnityEngine.Events.UnityAction)delegate()
				{
					GameSettingMenu.Instance.ChangeTab(this.Id, false);
				});
				GameOptionsMenu gameOptionsMenu = UnityEngine.Object.Instantiate<GameOptionsMenu>(GameSettingMenu.Instance.GameSettingsTab, GameSettingMenu.Instance.GameSettingsTab.transform.parent);
				this.AUTab = gameOptionsMenu;
				gameOptionsMenu.name = this.Name;
				bool flag3 = !doNotDestroyMapPicker;
				if (flag3)
				{
					GameObjectExtensions.DestroyChildren(gameOptionsMenu.scrollBar.Inner);
				}
				this.AUTab.gameObject.SetActive(false);
			}
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00018DCB File Offset: 0x00016FCB
		internal void UpdateVisuals()
		{
			this.ShowOptions();
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00018DD8 File Offset: 0x00016FD8
		private void ShowOptions()
		{
			bool flag = this.AUTab == null;
			if (!flag)
			{
				this.AUTab.gameObject.SetActive(true);
				float num = 0f;
				foreach (OptionItem optionItem in this.Children)
				{
					bool flag2 = !(((optionItem != null) ? optionItem.Obj : null) == null);
					if (flag2)
					{
						int? num2 = (optionItem != null) ? new int?(optionItem.Tab.Id) : null;
						int id = this.Id;
						bool flag3 = !(num2.GetValueOrDefault() == id & num2 != null) || optionItem.Hide;
						if (flag3)
						{
							optionItem.Obj.gameObject.SetActive(false);
						}
						else
						{
							optionItem.Obj.gameObject.SetActive(true);
							float num3 = num;
							OptionHeaderItem optionHeaderItem = optionItem as OptionHeaderItem;
							bool flag4 = optionHeaderItem == null;
							float num4;
							if (flag4)
							{
								OptionTitleItem optionTitleItem = optionItem as OptionTitleItem;
								bool flag5 = optionTitleItem == null;
								if (flag5)
								{
									OptionDividerItem optionDividerItem = optionItem as OptionDividerItem;
									bool flag6 = optionDividerItem == null;
									if (flag6)
									{
										num4 = 0f;
									}
									else
									{
										num4 = optionDividerItem.Distance.Item1;
									}
								}
								else
								{
									num4 = optionTitleItem.Distance.Item1;
								}
							}
							else
							{
								num4 = optionHeaderItem.Distance.Item1;
							}
							num = num3 + num4;
							bool isOption = optionItem.IsOption;
							if (isOption)
							{
								optionItem.Obj.transform.localPosition = new Vector3(1.4f, 2f - 1f * num, 0f);
							}
							else
							{
								optionItem.Obj.transform.localPosition = new Vector3(-0.6f, 2f - 1f * num, 0f);
							}
							float num5 = num;
							OptionHeaderItem optionHeaderItem2 = optionItem as OptionHeaderItem;
							bool flag7 = optionHeaderItem2 == null;
							if (flag7)
							{
								OptionTitleItem optionTitleItem2 = optionItem as OptionTitleItem;
								bool flag8 = optionTitleItem2 == null;
								if (flag8)
								{
									OptionDividerItem optionDividerItem2 = optionItem as OptionDividerItem;
									bool flag9 = optionDividerItem2 == null;
									if (flag9)
									{
										num4 = 0.45f;
									}
									else
									{
										num4 = optionDividerItem2.Distance.Item2;
									}
								}
								else
								{
									num4 = optionTitleItem2.Distance.Item2;
								}
							}
							else
							{
								num4 = optionHeaderItem2.Distance.Item2;
							}
							num = num5 + num4;
							optionItem.UpdateVisuals(false);
						}
					}
				}
				GameOptionsMenu autab = this.AUTab;
				bool flag10 = autab != null;
				if (flag10)
				{
					Scroller scrollBar = autab.scrollBar;
					bool flag11 = scrollBar != null;
					if (flag11)
					{
						scrollBar.SetYBoundsMax(num - 2.5f);
					}
				}
				GameOptionsMenu autab2 = this.AUTab;
				bool flag12 = autab2 == null;
				if (!flag12)
				{
					Scroller scrollBar2 = autab2.scrollBar;
					bool flag13 = scrollBar2 == null;
					if (!flag13)
					{
						scrollBar2.ScrollRelative(new Vector2(0f, 0f));
					}
				}
			}
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00019118 File Offset: 0x00017318
		internal static void FindOptions(string name)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400014A RID: 330
		internal static List<OptionTab> AllTabs = new List<OptionTab>();

		// Token: 0x0400014B RID: 331
		internal readonly List<OptionItem> Children = new List<OptionItem>();
	}
}
