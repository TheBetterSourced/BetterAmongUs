using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Modules;
using HarmonyLib;
using TMPro;

namespace BetterAmongUs.Patches.Client
{
	// Token: 0x0200003B RID: 59
	[HarmonyPatch(typeof(VersionShower))]
	internal static class VersionShowerPatch
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x00009B40 File Offset: 0x00007D40
		
		[HarmonyPatch("Start")]
		[HarmonyPostfix]
		private static void Postfix(VersionShower __instance)
		{
			string @string = Translator.GetString("BAUMark", null, false, true, false);
			string string2 = Translator.GetString("BAU", null, false, true, false);
			TMP_Text text = __instance.text;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 7);
			defaultInterpolatedStringHandler.AppendLiteral("<color=#0dff00>");
			defaultInterpolatedStringHandler.AppendFormatted(@string);
			defaultInterpolatedStringHandler.AppendFormatted(string2);
			defaultInterpolatedStringHandler.AppendFormatted(@string);
			defaultInterpolatedStringHandler.AppendLiteral(" ");
			defaultInterpolatedStringHandler.AppendFormatted(BAUPlugin.GetVersionText(false));
			defaultInterpolatedStringHandler.AppendLiteral("</color> <color=#ababab>~</color> ");
			defaultInterpolatedStringHandler.AppendFormatted(Utils.GetPlatformName(BAUPlugin.PlatformData.Platform, false));
			defaultInterpolatedStringHandler.AppendLiteral(" v");
			defaultInterpolatedStringHandler.AppendFormatted(BAUPlugin.AmongUsVersion);
			defaultInterpolatedStringHandler.AppendLiteral(" (");
			defaultInterpolatedStringHandler.AppendFormatted(BAUPlugin.AppVersion);
			defaultInterpolatedStringHandler.AppendLiteral(")");
			text.text = defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}
}
