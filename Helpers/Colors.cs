using System;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BetterAmongUs.Helpers
{
	// Token: 0x020000C1 RID: 193
	
	
	internal static class Colors
	{
		// Token: 0x0600042A RID: 1066 RVA: 0x00019AAC File Offset: 0x00017CAC
		internal static string ToColor(this string str, Color color)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
			defaultInterpolatedStringHandler.AppendLiteral("<");
			defaultInterpolatedStringHandler.AppendFormatted(color.ColorToHex());
			defaultInterpolatedStringHandler.AppendLiteral(">");
			defaultInterpolatedStringHandler.AppendFormatted(str);
			defaultInterpolatedStringHandler.AppendLiteral("</color>");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00019B10 File Offset: 0x00017D10
		internal static Color ToColor(this Color oldColor, Color newColor)
		{
			return new Color(newColor.r, newColor.g, newColor.b, oldColor.a);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00019B40 File Offset: 0x00017D40
		internal static Color ToAlpha(this Color oldColor, float alpha)
		{
			return new Color(oldColor.r, oldColor.g, oldColor.b, alpha);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00019B6C File Offset: 0x00017D6C
		internal static string Color32ToHex(this Color32 color)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 4);
			defaultInterpolatedStringHandler.AppendLiteral("#");
			defaultInterpolatedStringHandler.AppendFormatted<byte>(color.r, "X2");
			defaultInterpolatedStringHandler.AppendFormatted<byte>(color.g, "X2");
			defaultInterpolatedStringHandler.AppendFormatted<byte>(color.b, "X2");
			defaultInterpolatedStringHandler.AppendFormatted<int>(255, "X2");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00019BE8 File Offset: 0x00017DE8
		internal static string ColorToHex(this Color color)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 4);
			defaultInterpolatedStringHandler.AppendLiteral("#");
			defaultInterpolatedStringHandler.AppendFormatted<float>(color.r, "X2");
			defaultInterpolatedStringHandler.AppendFormatted<float>(color.g, "X2");
			defaultInterpolatedStringHandler.AppendFormatted<float>(color.b, "X2");
			defaultInterpolatedStringHandler.AppendFormatted<int>(255, "X2");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00019C64 File Offset: 0x00017E64
		internal static Color HexToColor(this string hex)
		{
			bool flag = hex.StartsWith("#");
			if (flag)
			{
				hex = hex.Substring(1);
			}
			byte b = byte.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
			byte b2 = byte.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
			byte b3 = byte.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
			return new Color32(b, b2, b3, byte.MaxValue);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00019CE0 File Offset: 0x00017EE0
		internal static Color32 ColorToColor32(this Color color)
		{
			return new Color32((byte)(color.r * 255f), (byte)(color.g * 255f), (byte)(color.b * 255f), (byte)(color.a * 255f));
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00019D2C File Offset: 0x00017F2C
		
		internal static Color LerpColor( this Color[] colors, (float min, float max) lerpRange, float t, bool reverse = false)
		{
			float num = Mathf.InverseLerp(lerpRange.Item1, lerpRange.Item2, t);
			bool flag = colors.Length == 1;
			Color result;
			if (flag)
			{
				result = colors[0];
			}
			else
			{
				if (reverse)
				{
					colors.Reverse<Color>();
				}
				bool flag2 = num <= 0f;
				if (flag2)
				{
					result = colors[0];
				}
				else
				{
					bool flag3 = num >= 1f;
					if (flag3)
					{
						result = colors[colors.Length - 1];
					}
					else
					{
						float num2 = 1f / (float)(colors.Length - 1);
						int num3 = (int)(num / num2);
						float num4 = (num - (float)num3 * num2) / num2;
						result = Color.Lerp(colors[num3], colors[num3 + 1], num4);
					}
				}
			}
			return result;
		}

		// Token: 0x04000159 RID: 345
		internal static readonly Color CrewmateBlue = new Color32(140, byte.MaxValue, byte.MaxValue, byte.MaxValue);

		// Token: 0x0400015A RID: 346
		internal static readonly Color ImpostorRed = new Color32(byte.MaxValue, 25, 25, byte.MaxValue);
	}
}
