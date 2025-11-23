using System;
using System.Runtime.CompilerServices;
using BepInEx.Configuration;
using Il2CppSystem.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BetterAmongUs.Modules
{
	// Token: 0x02000052 RID: 82
	
	
	internal class ClientOptionItem
	{
		// Token: 0x0600019F RID: 415 RVA: 0x0000D6CC File Offset: 0x0000B8CC
		public ClientOptionItem(string name, ConfigEntry<bool> config, OptionsMenuBehaviour optionsMenuBehaviour, Action additionalOnClickAction = null, Func<bool> toggleCheck = null, bool IsToggle = true)
		{
			try
			{
				this.Config = config;
				ToggleButtonBehaviour disableMouseMovement = optionsMenuBehaviour.DisableMouseMovement;
				bool flag = ClientOptionItem.CustomBackground == null;
				if (flag)
				{
					ClientOptionItem.numOptions = 0;
					ClientOptionItem.CustomBackground = UnityEngine.Object.Instantiate<SpriteRenderer>(optionsMenuBehaviour.Background, optionsMenuBehaviour.transform);
					ClientOptionItem.CustomBackground.name = "CustomBackground";
					ClientOptionItem.CustomBackground.transform.localScale = new Vector3(0.9f, 0.9f, 1f);
					ClientOptionItem.CustomBackground.transform.localPosition += Vector3.back * 8f;
					ClientOptionItem.CustomBackground.gameObject.SetActive(false);
					ToggleButtonBehaviour toggleButtonBehaviour = UnityEngine.Object.Instantiate<ToggleButtonBehaviour>(disableMouseMovement, ClientOptionItem.CustomBackground.transform);
					toggleButtonBehaviour.transform.localPosition = new Vector3(1.3f, -2.3f, -6f);
					toggleButtonBehaviour.name = "Back";
					toggleButtonBehaviour.Text.text = "Back";
					toggleButtonBehaviour.Background.color = Palette.DisabledGrey;
					PassiveButton component = toggleButtonBehaviour.GetComponent<PassiveButton>();
					component.OnClick = new Button.ButtonClickedEvent();
					component.OnClick.AddListener((UnityEngine.Events.UnityAction)delegate()
					{
						ClientOptionItem.CustomBackground.gameObject.SetActive(false);
					});
					Il2CppSystem.Collections.Generic.List<UiElement> controllerSelectable = optionsMenuBehaviour.ControllerSelectable;
					PassiveButton passiveButton = null;
					PassiveButton passiveButton2 = null;
					foreach (UiElement uiElement in controllerSelectable)
					{
						bool flag2 = !(uiElement == null);
						if (flag2)
						{
							bool flag3 = uiElement.name == "LeaveGameButton";
							if (flag3)
							{
								passiveButton = uiElement.GetComponent<PassiveButton>();
							}
							else
							{
								bool flag4 = uiElement.name == "ReturnToGameButton";
								if (flag4)
								{
									passiveButton2 = uiElement.GetComponent<PassiveButton>();
								}
							}
						}
					}
					Transform parent = disableMouseMovement.transform.parent.parent.parent;
					ToggleButtonBehaviour toggleButtonBehaviour2 = UnityEngine.Object.Instantiate<ToggleButtonBehaviour>(disableMouseMovement, parent);
					Transform transform = toggleButtonBehaviour2.transform;
					bool flag5 = passiveButton == null;
					Vector3? vector;
					if (flag5)
					{
						vector = null;
					}
					else
					{
						Transform transform2 = passiveButton.transform;
						vector = ((transform2 != null) ? new Vector3?(transform2.localPosition) : null);
					}
					transform.localPosition = (vector ?? new Vector3(0f, -2.4f, 1f));
					toggleButtonBehaviour2.name = "Better Options";
					toggleButtonBehaviour2.Text.text = Translator.GetString("BetterOption", null, false, true, false);
					toggleButtonBehaviour2.Background.color = new Color32(0, 150, 0, byte.MaxValue);
					PassiveButton component2 = toggleButtonBehaviour2.GetComponent<PassiveButton>();
					component2.OnClick = new Button.ButtonClickedEvent();
					component2.OnClick.AddListener((UnityEngine.Events.UnityAction)delegate()
					{
						ClientOptionItem.CustomBackground.gameObject.SetActive(true);
					});
					bool flag6 = passiveButton != null;
					if (flag6)
					{
						passiveButton.transform.localPosition = new Vector3(-1.35f, -2.411f, -1f);
					}
					bool flag7 = passiveButton2 != null;
					if (flag7)
					{
						passiveButton2.transform.localPosition = new Vector3(1.35f, -2.411f, -1f);
					}
				}
				this.ToggleButton = UnityEngine.Object.Instantiate<ToggleButtonBehaviour>(disableMouseMovement, ClientOptionItem.CustomBackground.transform);
				this.ToggleButton.transform.localPosition = new Vector3((ClientOptionItem.numOptions % 2 == 0) ? -1.3f : 1.3f, 2.2f - 0.5f * (float)(ClientOptionItem.numOptions / 2), -6f);
				this.ToggleButton.name = name;
				this.ToggleButton.Text.text = name;
				TextMeshPro text = this.ToggleButton.Text;
				TextMeshPro textMeshPro = text;
				textMeshPro.text += ((this.Config != null && this.Config.Value) ? ": On" : ": Off");
				PassiveButton component3 = this.ToggleButton.GetComponent<PassiveButton>();
				component3.OnClick = new Button.ButtonClickedEvent();
				bool flag8 = !IsToggle;
				if (flag8)
				{
					this.ToggleButton.Text.text = name;
					ButtonRolloverHandler rollover = this.ToggleButton.Rollover;
					bool flag9 = rollover != null;
					if (flag9)
					{
						rollover.ChangeOutColor(new Color(0f, 150f, 0f, 255f));
					}
					this.ToggleButton.Text.color = new Color(1f, 1f, 1f, 1f);
					component3.OnClick.AddListener((UnityEngine.Events.UnityAction)delegate()
					{
						bool flag10 = !toggleCheck();
						if (!flag10)
						{
							Action additionalOnClickAction2 = additionalOnClickAction;
							bool flag11 = additionalOnClickAction2 == null;
							if (!flag11)
							{
								additionalOnClickAction2();
							}
						}
					});
				}
				else
				{
					component3.OnClick.AddListener((UnityEngine.Events.UnityAction)delegate()
					{
						bool flag10 = !toggleCheck();
						if (!flag10)
						{
							bool flag11 = config != null;
							if (flag11)
							{
								config.Value = !config.Value;
							}
							this.UpdateToggle();
							Action additionalOnClickAction2 = additionalOnClickAction;
							bool flag12 = additionalOnClickAction2 == null;
							if (!flag12)
							{
								additionalOnClickAction2();
							}
						}
					});
					this.UpdateToggle();
				}
			}
			finally
			{
				ClientOptionItem.numOptions++;
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000DC54 File Offset: 0x0000BE54
		internal static ClientOptionItem Create(string name, ConfigEntry<bool> config, OptionsMenuBehaviour optionsMenuBehaviour, Action additionalOnClickAction = null, Func<bool> toggleCheck = null, bool IsToggle = true)
		{
			bool flag = toggleCheck == null;
			if (flag)
			{
				toggleCheck = (() => true);
			}
			return new ClientOptionItem(name, config, optionsMenuBehaviour, additionalOnClickAction, toggleCheck, IsToggle);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000DCA0 File Offset: 0x0000BEA0
		internal void UpdateToggle()
		{
			bool flag = this.ToggleButton == null;
			if (!flag)
			{
				Color32 color = (this.Config != null && this.Config.Value) ? new Color32(0, 150, 0, byte.MaxValue) : new Color32(77, 77, 77, byte.MaxValue);
				Color color2 = (this.Config != null && this.Config.Value) ? new Color(1f, 1f, 1f, 1f) : new Color(1f, 1f, 1f, 0.5f);
				this.ToggleButton.Background.color = color;
				ButtonRolloverHandler rollover = this.ToggleButton.Rollover;
				bool flag2 = rollover != null;
				if (flag2)
				{
					rollover.ChangeOutColor(color);
				}
				this.ToggleButton.Text.color = color2;
				this.ToggleButton.Text.text = this.ToggleButton.name;
				TextMeshPro text = this.ToggleButton.Text;
				TextMeshPro textMeshPro = text;
				textMeshPro.text += ((this.Config != null && this.Config.Value) ? ": On" : ": Off");
			}
		}

		// Token: 0x040000E2 RID: 226
		internal ConfigEntry<bool> Config;

		// Token: 0x040000E3 RID: 227
		internal ToggleButtonBehaviour ToggleButton;

		// Token: 0x040000E4 RID: 228
		internal static SpriteRenderer CustomBackground;

		// Token: 0x040000E5 RID: 229
		private static int numOptions;
	}
}
