using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Data;
using TMPro;
using UnityEngine;

namespace BetterAmongUs.Items.OptionItems
{
	// Token: 0x020000B1 RID: 177
	
	
	internal abstract class OptionItem< T> : OptionItem
	{
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000371 RID: 881 RVA: 0x00016C64 File Offset: 0x00014E64
		// (set) Token: 0x06000372 RID: 882 RVA: 0x00016C6C File Offset: 0x00014E6C
		protected TextMeshPro TitleTMP { get; set; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000373 RID: 883 RVA: 0x00016C75 File Offset: 0x00014E75
		// (set) Token: 0x06000374 RID: 884 RVA: 0x00016C7D File Offset: 0x00014E7D
		protected TextMeshPro ValueTMP { get; set; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000375 RID: 885 RVA: 0x00016C86 File Offset: 0x00014E86
		// (set) Token: 0x06000376 RID: 886 RVA: 0x00016C8E File Offset: 0x00014E8E
		private bool HasLoadValue { get; set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000377 RID: 887 RVA: 0x00016C97 File Offset: 0x00014E97
		// (set) Token: 0x06000378 RID: 888 RVA: 0x00016C9F File Offset: 0x00014E9F
		protected T Value { get; set; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00016CA8 File Offset: 0x00014EA8
		// (set) Token: 0x0600037A RID: 890 RVA: 0x00016CB0 File Offset: 0x00014EB0
		protected T DefaultValue { get; set; }

		// Token: 0x0600037B RID: 891 RVA: 0x00016CBC File Offset: 0x00014EBC
		internal virtual T GetValue()
		{
			return this.Value;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00016CD4 File Offset: 0x00014ED4
		internal virtual T GetDefaultValue()
		{
			return this.DefaultValue;
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00016CEC File Offset: 0x00014EEC
		internal override string ValueAsString()
		{
			T value = this.Value;
			return ((value != null) ? value.ToString() : null) ?? string.Empty;
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00016D26 File Offset: 0x00014F26
		internal override void SetToDefault()
		{
			this.Value = this.DefaultValue;
		}

		// Token: 0x0600037F RID: 895
		protected abstract void CreateBehavior();

		// Token: 0x06000380 RID: 896 RVA: 0x00016D36 File Offset: 0x00014F36
		internal virtual void OnValueChange(T oldValue, T newValue)
		{
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00016D3C File Offset: 0x00014F3C
		protected void SetupText(TextMeshPro textPro)
		{
			GameObjectExtensions.SetLocalX(textPro.transform, -2.5f);
			GameObjectExtensions.SetLocalY(textPro.transform, -0.05f);
			textPro.alignment = (TextAlignmentOptions)516;
			textPro.enableWordWrapping = false;
			textPro.enableAutoSizing = true;
			textPro.fontSize = 3.3f;
			textPro.fontSizeMax = 3.3f;
			textPro.fontSizeMin = 1f;
			textPro.rectTransform.sizeDelta = new Vector2(4.5f, 1f);
			textPro.outlineColor = Color.black;
			textPro.outlineWidth = 0.25f;
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00016DE4 File Offset: 0x00014FE4
		protected virtual void SetupOptionBehavior()
		{
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00016DE8 File Offset: 0x00014FE8
		protected void SetOptionVisuals()
		{
			bool flag = base.Option != null;
			if (flag)
			{
				float num = 1f - 0.25f * (float)base.GetChildIndex();
				base.Option.LabelBackground.color = new Color(num, num, num, 1f);
				GameObjectExtensions.SetLocalZ(base.Option.LabelBackground.transform, 1f);
				base.Option.LabelBackground.transform.localScale = new Vector3(1.6f, 0.8f, 1f);
				GameObjectExtensions.SetLocalX(base.Option.LabelBackground.transform, -2.4f);
				float num2 = 0f + 0.1f * (float)base.GetChildIndex();
				bool flag2 = num2 > 0f;
				if (flag2)
				{
					bool flag3 = this.TitleTMP != null;
					if (flag3)
					{
						this.TitleTMP.rectTransform.sizeDelta -= new Vector2(num2 * 2.5f, 0f);
						GameObjectExtensions.SetLocalX(this.TitleTMP.transform, this.TitleTMP.transform.localPosition.x + num2 * 2.5f);
					}
					Vector3 localPosition = base.Option.LabelBackground.transform.localPosition;
					Vector3 localScale = base.Option.LabelBackground.transform.localScale;
					base.Option.LabelBackground.transform.localPosition = new Vector3(localPosition.x + num2 * 1.8f, localPosition.y, localPosition.z);
					base.Option.LabelBackground.transform.localScale = new Vector3(localScale.x - num2, localScale.y, localScale.z);
				}
			}
			this.UpdateVisuals(true);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00016FD4 File Offset: 0x000151D4
		internal virtual void SetValue(T newValue)
		{
			T value = this.Value;
			this.Value = newValue;
			this.UpdateVisuals(true);
			base.PopNotification("");
			this.Save();
			this.OnValueChange(value, newValue);
			this.OnValueChangeAction(this);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00017024 File Offset: 0x00015224
		internal override void TryLoad(bool forceLoad = false)
		{
			bool flag = !this.CanLoad;
			if (!flag)
			{
				bool flag2 = !this.HasLoadValue || forceLoad;
				if (flag2)
				{
					this.HasLoadValue = true;
					this.Load();
				}
			}
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00017064 File Offset: 0x00015264
		protected virtual void Load()
		{
			bool flag = !this.CanLoad;
			if (!flag)
			{
				bool flag2 = base._id == null;
				if (!flag2)
				{
					this.Value = BetterDataManager.LoadSetting<T>(base.Id, this.DefaultValue);
				}
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x000170B4 File Offset: 0x000152B4
		internal virtual void Save()
		{
			bool flag = !this.CanLoad;
			if (!flag)
			{
				bool flag2 = base._id == null;
				if (!flag2)
				{
					BetterDataManager.SaveSetting(base.Id, this.Value);
				}
			}
		}

		// Token: 0x04000133 RID: 307
		internal Action<OptionItem> OnValueChangeAction = delegate(OptionItem opt)
		{
		};
	}
}
