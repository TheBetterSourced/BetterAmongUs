using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;

namespace BetterAmongUs.Patches.Client
{
	// Token: 0x0200003A RID: 58
	
	
	[HarmonyPatch]
	internal static class StandaloneSteamPatch
	{
		// Token: 0x060000BF RID: 191 RVA: 0x00009AAC File Offset: 0x00007CAC
		[HarmonyPrepare]
		private static bool Prepare()
		{
			return StandaloneSteamPatch._type != null;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00009ACC File Offset: 0x00007CCC
		[HarmonyTargetMethod]
		private static MethodBase TargetMethod()
		{
			return AccessTools.Method(StandaloneSteamPatch._type, "RestartAppIfNecessary", null, null);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00009AF0 File Offset: 0x00007CF0
		private static bool Prefix(out bool __result)
		{
			bool flag = !File.Exists("steam_appid.txt");
			if (flag)
			{
				File.WriteAllText("steam_appid.txt", "945360");
			}
			return __result = false;
		}

		// Token: 0x0400006A RID: 106
		private static readonly Type _type = Type.GetType("Steamworks.SteamAPI, Assembly-CSharp-firstpass", false);
	}
}
