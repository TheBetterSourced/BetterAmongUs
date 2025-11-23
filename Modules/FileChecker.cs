using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace BetterAmongUs.Modules
{
	// Token: 0x02000054 RID: 84
	
	
	internal class FileChecker
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x0000DFD3 File Offset: 0x0000C1D3
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x0000DFDA File Offset: 0x0000C1DA
		internal static string WarningMsg { get; private set; } = string.Empty;

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x0000DFE2 File Offset: 0x0000C1E2
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x0000DFE9 File Offset: 0x0000C1E9
		internal static bool HasShownWarning { get; set; } = false;

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001AA RID: 426 RVA: 0x0000DFF4 File Offset: 0x0000C1F4
		internal static bool HasUnauthorizedFileOrMod
		{
			get
			{
				return FileChecker.hasUnauthorizedFileOrMod && (!BAUPlugin.MyData.IsDev() || !BAUPlugin.MyData.IsVerified());
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000E02C File Offset: 0x0000C22C
		internal static void Initialize()
		{
			bool flag = FileChecker.enabled;
			if (!flag)
			{
				FileChecker.enabled = true;
				AppDomain.CurrentDomain.AssemblyLoad += delegate(object sender, AssemblyLoadEventArgs args)
				{
					FileChecker.CheckUnauthorizedAssemblies();
					FileChecker.CheckUnauthorizedFiles();
				};
				FileChecker.fileWatcher = new FileSystemWatcher(Environment.CurrentDirectory)
				{
					NotifyFilter = (NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.LastWrite),
					IncludeSubdirectories = true
				};
				FileChecker.fileWatcher.Created += delegate(object sender, FileSystemEventArgs args)
				{
					FileChecker.CheckUnauthorizedFiles();
				};
				FileChecker.fileWatcher.Deleted += delegate(object sender, FileSystemEventArgs args)
				{
					FileChecker.CheckUnauthorizedFiles();
				};
				FileChecker.fileWatcher.EnableRaisingEvents = true;
				FileChecker.CheckUnauthorizedFiles();
				FileChecker.CheckUnauthorizedAssemblies();
			}
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000E108 File Offset: 0x0000C308
		private static void CheckUnauthorizedFiles()
		{
			bool flag = FileChecker.hasUnauthorizedFileOrMod;
			if (!flag)
			{
				foreach (string path in FileChecker.UnauthorizedFiles)
				{
					bool flag2 = File.Exists(Path.Combine(Environment.CurrentDirectory, path));
					if (flag2)
					{
						FileChecker.WarningMsg = "<#D20200>Unauthorized File Detected</color>\n<#9D9D9D><size=70%>Look in logs for further information!</size></color>";
						Logger.Warning("Unauthorized File: " + Path.Combine(Environment.CurrentDirectory, path), "Warning", false, true);
						bool isInGame = GameState.IsInGame;
						if (isInGame)
						{
							SceneChanger.ChangeScene("MainMenu");
						}
						FileChecker.hasUnauthorizedFileOrMod = true;
						break;
					}
				}
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000E1A4 File Offset: 0x0000C3A4
		private static void CheckUnauthorizedAssemblies()
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				Assembly assembly = assemblies[i];
				bool flag = !FileChecker._processedAssemblies.Contains(assembly) && !assembly.IsDynamic;
				if (flag)
				{
					FileChecker._processedAssemblies.Add(assembly);
					bool flag2 = FileChecker.UntrustedNamespaces.Any((string ns) => assembly.FullName.Contains(ns, StringComparison.OrdinalIgnoreCase));
					if (flag2)
					{
						bool flag3 = !FileChecker.TrustedNamespaces.Any((string ns) => assembly.FullName.Contains(ns, StringComparison.OrdinalIgnoreCase));
						if (flag3)
						{
							FileChecker.WarningMsg = "<#D20200>Untrusted Assembly Detected</color>\n<#9D9D9D><size=70%>Look in logs for further information!</size></color>";
							Logger.Warning("Unauthorized Assembly: " + assembly.FullName + " (Untrusted Namespace)", "Warning", false, true);
							FileChecker.hasUnauthorizedFileOrMod = true;
						}
					}
					else
					{
						bool flag4 = !FileChecker.TrustedNamespaces.Any((string ns) => assembly.FullName.Contains(ns, StringComparison.OrdinalIgnoreCase));
						if (flag4)
						{
							FileChecker.WarningMsg = "<#D20200>Unregistered Assembly Detected</color>\n<#9D9D9D><size=70%>Look in logs for further information!</size></color>";
							Logger.Warning("Unauthorized Assembly: " + assembly.FullName + " (Unregistered Namespace)", "Warning", false, true);
							FileChecker.hasUnauthorizedFileOrMod = true;
						}
						else
						{
							bool flag5 = !FileChecker.IsSafeLocation(assembly);
							if (flag5)
							{
								FileChecker.WarningMsg = "<#D20200>Unregistered Assembly Location Detected</color>\n<#9D9D9D><size=70%>Look in logs for further information!</size></color>";
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 2);
								defaultInterpolatedStringHandler.AppendLiteral("Unauthorized Assembly: ");
								defaultInterpolatedStringHandler.AppendFormatted(assembly.FullName);
								defaultInterpolatedStringHandler.AppendLiteral(" (Unregistered Location: ");
								defaultInterpolatedStringHandler.AppendFormatted(assembly.Location);
								defaultInterpolatedStringHandler.AppendLiteral(")");
								Logger.Warning(defaultInterpolatedStringHandler.ToStringAndClear(), "Warning", false, true);
								FileChecker.hasUnauthorizedFileOrMod = true;
							}
						}
					}
				}
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000E391 File Offset: 0x0000C591
		internal static void SetHasUnauthorizedFileOrMod()
		{
			FileChecker.hasUnauthorizedFileOrMod = true;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000E39C File Offset: 0x0000C59C
		internal static void SetWarningMsg(string msg)
		{
			bool flag = string.IsNullOrEmpty(FileChecker.WarningMsg);
			if (flag)
			{
				FileChecker.WarningMsg = msg;
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000E3C4 File Offset: 0x0000C5C4
		private static bool IsSafeLocation(Assembly assembly)
		{
			return string.IsNullOrEmpty(assembly.Location) || FileChecker.TrustedPaths.Any((string path) => assembly.Location.StartsWith(path, StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x040000EA RID: 234
		private static bool enabled = false;

		// Token: 0x040000EB RID: 235
		private static FileSystemWatcher fileWatcher;

		// Token: 0x040000EC RID: 236
		private static bool hasUnauthorizedFileOrMod = false;

		// Token: 0x040000ED RID: 237
		private static readonly ReadOnlyCollection<string> TrustedNamespaces = new ReadOnlyCollection<string>(new List<string>
		{
			"System",
			"Unity",
			"Harmony",
			"BepInEx",
			"Microsoft",
			"Il2Cpp",
			"Hazel",
			"AppleAuth",
			"QRCoder",
			"MonoMod",
			"netstandard",
			"mscorlib",
			"AssetRipper",
			"Cpp2IL",
			"AsmResolver",
			"Iced",
			"CsvHelper",
			"SemanticVersioning",
			"Mono.Cecil",
			"Assembly-CSharp",
			"StableNameDotNet",
			"AmongUsCaching",
			"Disarm",
			"Gee.External.Capstone",
			"Rewired_Core",
			"AddressablesPlayAssetDelivery",
			"Newtonsoft.Json",
			"Assembly-CSharp-firstpass",
			"Sentry",
			"Rewired_Windows",
			"__Generated",
			"BetterAmongUs",
			"MCI",
			"CrowdedMod",
			"Mini.RegionInstall",
			"Unlock",
			"Skin"
		});

		// Token: 0x040000EE RID: 238
		private static readonly ReadOnlyCollection<string> UntrustedNamespaces = new ReadOnlyCollection<string>(new List<string>
		{
			"Sicko",
			"AmongUsMenu",
			"Malum",
			"GoatNetClient",
			"SM",
			"AUM",
			"GNC",
			"MM",
			"Cheat",
			"Menu",
			"Hack",
			"Exploit",
			"Bypass",
			"Crack",
			"Spoof"
		});

		// Token: 0x040000EF RID: 239
		private static readonly string[] TrustedPaths = new string[]
		{
			Environment.CurrentDirectory,
			Path.Combine(Environment.CurrentDirectory, "BepInEx")
		};

		// Token: 0x040000F0 RID: 240
		private static readonly string[] UnauthorizedFiles = new string[]
		{
			"version.dll",
			"sicko-settings.json",
			"sicko-log.txt",
			"sicko-prev-log.txt",
			"sicko-config",
			"settings.json",
			"aum-log.txt",
			"aum-prev-log.txt"
		};

		// Token: 0x040000F1 RID: 241
		private static readonly HashSet<Assembly> _processedAssemblies = new HashSet<Assembly>();
	}
}
