using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace BetterAmongUs.Helpers
{
	// Token: 0x020000C8 RID: 200
	
	
	internal static class ObjectHelper
	{
		// Token: 0x06000465 RID: 1125 RVA: 0x0001AF78 File Offset: 0x00019178
		internal static void DestroyObj(this GameObject obj)
		{
			bool flag = obj != null;
			if (flag)
			{
				UnityEngine.Object.Destroy(obj);
			}
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0001AF9C File Offset: 0x0001919C
		internal static void DestroyObj(this MonoBehaviour mono)
		{
			bool flag = mono != null;
			if (flag)
			{
				GameObject gameObject = mono.gameObject;
				bool flag2 = gameObject == null;
				if (!flag2)
				{
					gameObject.DestroyObj();
				}
			}
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0001AFD3 File Offset: 0x000191D3
		internal static void DestroyMono(this MonoBehaviour mono)
		{
			UnityEngine.Object.Destroy(mono);
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0001AFE0 File Offset: 0x000191E0
		internal static void DestroyTextTranslators(this GameObject obj)
		{
			Il2CppArrayBase<TextTranslatorTMP> componentsInChildren = obj.GetComponentsInChildren<TextTranslatorTMP>();
			bool flag = componentsInChildren.Length > 0;
			if (flag)
			{
				foreach (TextTranslatorTMP mono in componentsInChildren)
				{
					mono.DestroyMono();
				}
			}
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0001B044 File Offset: 0x00019244
		internal static void DestroyTextTranslators(this MonoBehaviour mono)
		{
			mono.gameObject.DestroyTextTranslators();
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0001B054 File Offset: 0x00019254
		internal static void SetSpriteColors(this GameObject go, Color color)
		{
			foreach (SpriteRenderer spriteRenderer in go.GetComponentsInChildren<SpriteRenderer>(true))
			{
				spriteRenderer.color = color;
			}
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0001B0A8 File Offset: 0x000192A8
		internal static void SetSpriteColors(this GameObject go, Action<SpriteRenderer> setSprite)
		{
			foreach (SpriteRenderer obj in go.GetComponentsInChildren<SpriteRenderer>(true))
			{
				setSprite(obj);
			}
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0001B0FC File Offset: 0x000192FC
		internal static void SetUIColors(this GameObject go, params string[] avoidGoName)
		{
			go.SetUIColors(null, null, avoidGoName);
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0001B11C File Offset: 0x0001931C
		internal static void SetUIColors(this GameObject go, Func<SpriteRenderer, bool> check = null, params string[] avoidGoName)
		{
			go.SetUIColors(null, check, avoidGoName);
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0001B13C File Offset: 0x0001933C
		internal static void SetUIColors(this GameObject go, Color? color = null, Func<SpriteRenderer, bool> check = null, params string[] avoidGoName)
		{
			using (IEnumerator<SpriteRenderer> enumerator = go.GetComponentsInChildren<SpriteRenderer>(true).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SpriteRenderer sprite = enumerator.Current;
					bool flag = !avoidGoName.Any((string name) => sprite.gameObject.name == name) && (check == null || check(sprite));
					if (flag)
					{
						ObjectHelper.AddColor(sprite, color);
					}
				}
			}
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0001B1D4 File Offset: 0x000193D4
		internal static void AddColor(SpriteRenderer sprite, Color? color = null)
		{
			Color value = color.GetValueOrDefault();
			bool flag = color == null;
			if (flag)
			{
				value = Color.green;
				color = new Color?(value);
			}
			sprite.color = sprite.color * 0.6f + color.Value * 0.5f;
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0001B238 File Offset: 0x00019438
		internal static void SetLayers(this GameObject go, string layerName)
		{
			int num = LayerMask.NameToLayer(layerName);
			bool flag = num == -1;
			if (!flag)
			{
				Transform[] array = go.GetComponentsInChildren<Transform>(true);
				for (int i = 0; i < array.Length; i++)
				{
					array[i].gameObject.layer = num;
				}
			}
		}
	}
}
