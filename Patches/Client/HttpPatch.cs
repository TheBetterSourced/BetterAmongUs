using System;
using System.Runtime.CompilerServices;
using System.Text;
using HarmonyLib;
using UnityEngine.Networking;

namespace BetterAmongUs.Patches.Client
{
	// Token: 0x02000035 RID: 53
	
	
	[HarmonyPatch]
	internal static class HttpPatch
	{
		// Token: 0x060000AD RID: 173 RVA: 0x00008B8C File Offset: 0x00006D8C
		public static string GetHeader()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("1.3.0");
			stringBuilder.Append(';');
			stringBuilder.Append(Enum.GetName<ReleaseTypes>(ModInfo.ReleaseBuildType));
			stringBuilder.Append(';');
			stringBuilder.Append(true);
			stringBuilder.Append('/');
			stringBuilder.Append("3");
			stringBuilder.Append('/');
			stringBuilder.Append("0");
			return stringBuilder.ToString();
		}

		// Token: 0x0200011D RID: 285
		
		[HarmonyPatch(typeof(UnityWebRequest), "SendWebRequest")]
		private static class SendWebRequestPatch
		{
			// Token: 0x06000627 RID: 1575 RVA: 0x00023CC0 File Offset: 0x00021EC0
			private static void Prefix(UnityWebRequest __instance)
			{
				bool flag = new Uri(__instance.url).AbsolutePath.Contains("/api/games");
				if (flag)
				{
					__instance.SetRequestHeader("BAU-Mod", HttpPatch.GetHeader());
				}
			}

			// Token: 0x06000628 RID: 1576 RVA: 0x00023D00 File Offset: 0x00021F00
			private static void Postfix(UnityWebRequest __instance, UnityWebRequestAsyncOperation __result)
			{
				bool flag = new Uri(__instance.url).AbsolutePath.Contains("/api/games");
				if (flag)
				{
					try
					{
						bool flag2 = __result != null && __result.isDone;
						if (flag2)
						{
							long responseCode = __instance.responseCode;
							bool flag3 = responseCode >= 200L && responseCode < 300L;
							if (flag3)
							{
								bool flag4 = __instance.GetResponseHeader("BAU-Mod-Processed") != null;
								if (flag4)
								{
									Logger.Log("Connected to a supported Better Among Us matchmaking server", "Log", true, System.ConsoleColor.White, false);
								}
							}
							else
							{
								bool flag5 = responseCode == 500L;
								if (flag5)
								{
									Logger.Log("Authentication server error (500) - continuing without authentication", "Log", true, System.ConsoleColor.Yellow, false);
								}
							}
						}
					}
					catch
					{
					}
				}
			}
		}
	}
}
