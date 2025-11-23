using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BetterAmongUs.Data;
using BetterAmongUs.Helpers;
using BetterAmongUs.Modules;

namespace BetterAmongUs
{
	// Token: 0x02000009 RID: 9
	
	
	internal class Logger
	{
		// Token: 0x0600003A RID: 58 RVA: 0x00002AE8 File Offset: 0x00000CE8
		internal static void Log(string info, string tag = "Log", bool logConsole = true, System.ConsoleColor color = System.ConsoleColor.White, bool hostOnly = false)
		{
			try
			{
				bool flag = !hostOnly || GameState.IsHost;
				if (flag)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
					defaultInterpolatedStringHandler.AppendFormatted<DateTime>(DateTime.Now, "HH:mm");
					defaultInterpolatedStringHandler.AppendLiteral(" [BetterLog][");
					defaultInterpolatedStringHandler.AppendFormatted(tag);
					defaultInterpolatedStringHandler.AppendLiteral("]");
					string str = defaultInterpolatedStringHandler.ToStringAndClear();
					string path = Path.Combine(BetterDataManager.filePathFolder, "better-log.txt");
					string str2 = str + ": " + Utils.RemoveHtmlText(info);
					File.AppendAllText(path, str2 + Environment.NewLine);
					ManualLogSource logger = BAUPlugin.Logger;
					bool flag2;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(3, 2, out flag2);
					bool flag3 = flag2;
					if (flag3)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted<string>(tag);
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("] ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted<string>(info);
					}
					logger.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					if (logConsole)
					{
						ConsoleManager.SetConsoleColor(color);
						TextWriter consoleStream = ConsoleManager.ConsoleStream;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 3);
						defaultInterpolatedStringHandler.AppendFormatted<DateTime>(DateTime.Now, "HH:mm");
						defaultInterpolatedStringHandler.AppendLiteral(" BetterAmongUs[");
						defaultInterpolatedStringHandler.AppendFormatted(tag);
						defaultInterpolatedStringHandler.AppendLiteral("]: ");
						defaultInterpolatedStringHandler.AppendFormatted(Utils.RemoveHtmlText(info));
						consoleStream.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002C74 File Offset: 0x00000E74
		internal static void LogMethod(string info = "", Type runtimeType = null, bool hostOnly = false, [CallerFilePath] string callerFilePath = "", [CallerLineNumber] int callerLineNumber = 0, [CallerMemberName] string callerMemberName = "")
		{
			MethodBase method = new StackFrame(1, true).GetMethod();
			string name = method.Name;
			string text;
			bool flag = (text = ((runtimeType != null) ? runtimeType.FullName : null)) == null;
			if (flag)
			{
				Type declaringType = method.DeclaringType;
				text = ((declaringType != null) ? declaringType.FullName : null);
			}
			string value = text;
			bool flag2 = ((runtimeType != null) ? runtimeType.Name : null) == null;
			if (flag2)
			{
				Type declaringType2 = method.DeclaringType;
				bool flag3 = declaringType2 != null;
				if (flag3)
				{
					string name2 = declaringType2.Name;
				}
			}
			bool flag4 = !string.IsNullOrEmpty(info);
			string info2;
			if (flag4)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 6);
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(".");
				defaultInterpolatedStringHandler.AppendFormatted(name);
				defaultInterpolatedStringHandler.AppendLiteral(" was called from ");
				defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(callerFilePath));
				defaultInterpolatedStringHandler.AppendLiteral("(");
				defaultInterpolatedStringHandler.AppendFormatted<int>(callerLineNumber);
				defaultInterpolatedStringHandler.AppendLiteral(") in ");
				defaultInterpolatedStringHandler.AppendFormatted(callerMemberName);
				defaultInterpolatedStringHandler.AppendLiteral(". Info: ");
				defaultInterpolatedStringHandler.AppendFormatted(info);
				defaultInterpolatedStringHandler.AppendLiteral(".");
				info2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(25, 5);
				defaultInterpolatedStringHandler2.AppendFormatted(value);
				defaultInterpolatedStringHandler2.AppendLiteral(".");
				defaultInterpolatedStringHandler2.AppendFormatted(name);
				defaultInterpolatedStringHandler2.AppendLiteral(" was called from ");
				defaultInterpolatedStringHandler2.AppendFormatted(Path.GetFileName(callerFilePath));
				defaultInterpolatedStringHandler2.AppendLiteral("(");
				defaultInterpolatedStringHandler2.AppendFormatted<int>(callerLineNumber);
				defaultInterpolatedStringHandler2.AppendLiteral(") in ");
				defaultInterpolatedStringHandler2.AppendFormatted(callerMemberName);
				defaultInterpolatedStringHandler2.AppendLiteral(".");
				info2 = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			Logger.Log(info2, "MethodLog", hostOnly, System.ConsoleColor.White, false);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002E64 File Offset: 0x00001064
		internal static void LogMethodPrivate(string info = "", Type runtimeType = null, bool hostOnly = false, [CallerFilePath] string callerFilePath = "", [CallerLineNumber] int callerLineNumber = 0, [CallerMemberName] string callerMemberName = "")
		{
			MethodBase method = new StackFrame(1, true).GetMethod();
			string name = method.Name;
			string text;
			bool flag = (text = ((runtimeType != null) ? runtimeType.FullName : null)) == null;
			if (flag)
			{
				Type declaringType = method.DeclaringType;
				text = ((declaringType != null) ? declaringType.FullName : null);
			}
			string value = text;
			bool flag2 = ((runtimeType != null) ? runtimeType.Name : null) == null;
			if (flag2)
			{
				Type declaringType2 = method.DeclaringType;
				bool flag3 = declaringType2 != null;
				if (flag3)
				{
					string name2 = declaringType2.Name;
				}
			}
			bool flag4 = !string.IsNullOrEmpty(info);
			string info2;
			if (flag4)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 6);
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(".");
				defaultInterpolatedStringHandler.AppendFormatted(name);
				defaultInterpolatedStringHandler.AppendLiteral(" was called from ");
				defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(callerFilePath));
				defaultInterpolatedStringHandler.AppendLiteral("(");
				defaultInterpolatedStringHandler.AppendFormatted<int>(callerLineNumber);
				defaultInterpolatedStringHandler.AppendLiteral(") in ");
				defaultInterpolatedStringHandler.AppendFormatted(callerMemberName);
				defaultInterpolatedStringHandler.AppendLiteral(". Info: ");
				defaultInterpolatedStringHandler.AppendFormatted(info);
				defaultInterpolatedStringHandler.AppendLiteral(".");
				info2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(25, 5);
				defaultInterpolatedStringHandler2.AppendFormatted(value);
				defaultInterpolatedStringHandler2.AppendLiteral(".");
				defaultInterpolatedStringHandler2.AppendFormatted(name);
				defaultInterpolatedStringHandler2.AppendLiteral(" was called from ");
				defaultInterpolatedStringHandler2.AppendFormatted(Path.GetFileName(callerFilePath));
				defaultInterpolatedStringHandler2.AppendLiteral("(");
				defaultInterpolatedStringHandler2.AppendFormatted<int>(callerLineNumber);
				defaultInterpolatedStringHandler2.AppendLiteral(") in ");
				defaultInterpolatedStringHandler2.AppendFormatted(callerMemberName);
				defaultInterpolatedStringHandler2.AppendLiteral(".");
				info2 = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			Logger.LogPrivate(info2, "MethodLog", hostOnly);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003051 File Offset: 0x00001251
		internal static void LogHeader(string info, string tag = "LogHeader", bool hostOnly = false, bool logConsole = true)
		{
			Logger.Log("   >-------------- " + info + " --------------<", tag, logConsole, System.ConsoleColor.White, hostOnly);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000306F File Offset: 0x0000126F
		internal static void LogCheat(string info, string tag = "AntiCheat", bool hostOnly = false, bool logConsole = true)
		{
			Logger.Log(info, tag, logConsole, System.ConsoleColor.Green, hostOnly);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000307E File Offset: 0x0000127E
		internal static void Error(string info, string tag = "Error", bool hostOnly = false, bool logConsole = true)
		{
			Logger.Log(info, tag, logConsole, System.ConsoleColor.Red, hostOnly);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000308D File Offset: 0x0000128D
		internal static void Error(System.Exception ex, string tag = "Error", bool hostOnly = false, bool logConsole = true)
		{
			Logger.Log(ex.ToString(), tag, logConsole, System.ConsoleColor.Red, hostOnly);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000030A1 File Offset: 0x000012A1
		internal static void Warning(string info, string tag = "Warning", bool hostOnly = false, bool logConsole = true)
		{
			Logger.Log(info, tag, logConsole, System.ConsoleColor.Yellow, hostOnly);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000030B0 File Offset: 0x000012B0
		internal static void Test()
		{
			Logger.Log("------------------> TEST <------------------", "TEST", true, System.ConsoleColor.White, false);
			Logger.InGame("TEST", false);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000030D4 File Offset: 0x000012D4
		internal static void InGame(string info, bool hostOnly = false)
		{
			bool flag = hostOnly && !GameState.IsHost;
			if (!flag)
			{
				bool instanceExists = DestroyableSingleton<HudManager>.InstanceExists;
				if (instanceExists)
				{
					DestroyableSingleton<HudManager>.Instance.Notifier.AddDisconnectMessage(info);
				}
				Logger.Log(info, "InGame", true, System.ConsoleColor.White, hostOnly);
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003124 File Offset: 0x00001324
		internal static void LogPrivate(string info, string tag = "Log", bool hostOnly = false)
		{
			try
			{
				bool flag = !hostOnly || GameState.IsHost;
				if (flag)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 2);
					defaultInterpolatedStringHandler.AppendFormatted<DateTime>(DateTime.Now, "HH:mm");
					defaultInterpolatedStringHandler.AppendLiteral(" [BetterLog][PrivateLog][");
					defaultInterpolatedStringHandler.AppendFormatted(tag);
					defaultInterpolatedStringHandler.AppendLiteral("]");
					string str = defaultInterpolatedStringHandler.ToStringAndClear();
					string path = Path.Combine(BetterDataManager.filePathFolder, "better-log.txt");
					string str2 = str + ": " + Encryptor.Encrypt(info ?? "");
					File.AppendAllText(path, str2 + Environment.NewLine);
				}
			}
			catch
			{
			}
		}
	}
}
