using System;
using System.Runtime.CompilerServices;
using System.Text;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Commands
{
	// Token: 0x020000EA RID: 234
	
	
	[RegisterCommand]
	internal class MeCommand : BaseCommand
	{
		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x000200C0 File Offset: 0x0001E2C0
		internal override string Name
		{
			get
			{
				return "me";
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x000200D8 File Offset: 0x0001E2D8
		internal override string Description
		{
			get
			{
				return "Get information about your user data";
			}
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x000200F0 File Offset: 0x0001E2F0
		internal override void Run()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string value = "┌ •";
			string value2 = "├ •";
			string value3 = "└ •";
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
			appendInterpolatedStringHandler.AppendLiteral("<size=150%><b>");
			appendInterpolatedStringHandler.AppendFormatted(PlayerControl.LocalPlayer.GetPlayerNameAndColor());
			appendInterpolatedStringHandler.AppendLiteral(" UserData:</b></size>\n");
			stringBuilder3.Append(ref appendInterpolatedStringHandler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(51, 2, stringBuilder2);
			appendInterpolatedStringHandler.AppendFormatted(value);
			appendInterpolatedStringHandler.AppendLiteral(" <color=#008D00>Sponsor<#8A8A8A>:</color> ");
			appendInterpolatedStringHandler.AppendFormatted(MeCommand.FormatBool(BAUPlugin.MyData.IsSponsor()));
			appendInterpolatedStringHandler.AppendLiteral("</color>\n");
			stringBuilder4.Append(ref appendInterpolatedStringHandler);
			bool flag = BAUPlugin.MyData.IsSponsor();
			if (flag)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(39, 2, stringBuilder2);
				appendInterpolatedStringHandler.AppendFormatted(value2);
				appendInterpolatedStringHandler.AppendLiteral(" <color=#008D00>Sponsor Tier: ");
				appendInterpolatedStringHandler.AppendFormatted(MeCommand.GetSponsorTier());
				appendInterpolatedStringHandler.AppendLiteral("</color>\n");
				stringBuilder5.Append(ref appendInterpolatedStringHandler);
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(50, 2, stringBuilder2);
			appendInterpolatedStringHandler.AppendFormatted(value2);
			appendInterpolatedStringHandler.AppendLiteral(" <color=#8D1FB1>Tester<#8A8A8A>:</color> ");
			appendInterpolatedStringHandler.AppendFormatted(MeCommand.FormatBool(BAUPlugin.MyData.IsTester()));
			appendInterpolatedStringHandler.AppendLiteral("</color>\n");
			stringBuilder6.Append(ref appendInterpolatedStringHandler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			appendInterpolatedStringHandler = new StringBuilder.AppendInterpolatedStringHandler(47, 2, stringBuilder2);
			appendInterpolatedStringHandler.AppendFormatted(value3);
			appendInterpolatedStringHandler.AppendLiteral(" <color=#2F40FF>Dev<#8A8A8A>:</color> ");
			appendInterpolatedStringHandler.AppendFormatted(MeCommand.FormatBool(BAUPlugin.MyData.IsDev()));
			appendInterpolatedStringHandler.AppendLiteral("</color>\n");
			stringBuilder7.Append(ref appendInterpolatedStringHandler);
			BaseCommand.CommandResultText(stringBuilder.ToString(), false);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x000202D0 File Offset: 0x0001E4D0
		private static string FormatBool(bool @bool)
		{
			bool flag = !@bool;
			string result;
			if (flag)
			{
				result = "<#FF0600>〤</color>";
			}
			else
			{
				result = "<#00FF00>✓</color>";
			}
			return result;
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x000202F8 File Offset: 0x0001E4F8
		private static string GetSponsorTier()
		{
			bool flag = BAUPlugin.MyData.IsSponsorTier3();
			string result;
			if (flag)
			{
				result = "<#00FF83>3</color>";
			}
			else
			{
				bool flag2 = BAUPlugin.MyData.IsSponsorTier2();
				if (flag2)
				{
					result = "<#00FBFF>2</color>";
				}
				else
				{
					bool flag3 = BAUPlugin.MyData.IsSponsorTier1();
					if (flag3)
					{
						result = "<#007CFF>1</color>";
					}
					else
					{
						result = "<#818181>0</color>";
					}
				}
			}
			return result;
		}
	}
}
