using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using HarmonyLib;

namespace BetterAmongUs.Patches.Gameplay.UI
{
	// Token: 0x0200001C RID: 28
	[HarmonyPatch(typeof(ReportReasonScreen))]
	internal static class ReportReasonScreenPatch
	{
		// Token: 0x06000072 RID: 114 RVA: 0x00006000 File Offset: 0x00004200
		
		[HarmonyPatch("Show")]
		[HarmonyPrefix]
		private static void Show_Prefix(ref string playerName)
		{
			bool flag = Utils.IsHtmlText(playerName);
			if (flag)
			{
				string text = playerName.Split(new string[]
				{
					"<color=#ffea00>",
					"</color>"
				}, StringSplitOptions.None)[1];
				playerName = text;
			}
		}
	}
}
