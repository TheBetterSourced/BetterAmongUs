using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using BetterAmongUs.Data;
using BetterAmongUs.Data.Json;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Modules;
using BetterAmongUs.Network;
using BetterAmongUs.Network.Configs;
using BetterAmongUs.Patches.Gameplay.UI.Settings;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace BetterAmongUs
{
	// Token: 0x02000007 RID: 7
	
	
	[BepInPlugin("com.d1gq.betteramongus", "BetterAmongUs", "1.3.0")]
	[BepInProcess("Among Us.exe")]
	internal class BAUPlugin : BasePlugin
	{
		// Token: 0x0600000B RID: 11 RVA: 0x0000215C File Offset: 0x0000035C
		internal static string GetVersionText(bool newLine = false)
		{
			string str = string.Empty;
			string text = newLine ? "\n" : " ";
			switch (ModInfo.ReleaseBuildType)
			{
			case ReleaseTypes.Release:
				str = "v" + BAUPlugin.BetterAmongUsVersion;
				break;
			case ReleaseTypes.Beta:
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 3);
				defaultInterpolatedStringHandler.AppendLiteral("v");
				defaultInterpolatedStringHandler.AppendFormatted(BAUPlugin.BetterAmongUsVersion);
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral("Beta ");
				defaultInterpolatedStringHandler.AppendFormatted("0");
				str = defaultInterpolatedStringHandler.ToStringAndClear();
				break;
			}
			case ReleaseTypes.Dev:
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(5, 3);
				defaultInterpolatedStringHandler2.AppendLiteral("v");
				defaultInterpolatedStringHandler2.AppendFormatted(BAUPlugin.BetterAmongUsVersion);
				defaultInterpolatedStringHandler2.AppendFormatted(text);
				defaultInterpolatedStringHandler2.AppendLiteral("Dev ");
				defaultInterpolatedStringHandler2.AppendFormatted("10.28.2025");
				str = defaultInterpolatedStringHandler2.ToStringAndClear();
				break;
			}
			}
			return str + text + "Hotfix 3";
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002268 File Offset: 0x00000468
		internal static Harmony Harmony { get; } = new Harmony("com.d1gq.betteramongus");

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002270 File Offset: 0x00000470
		internal static string BetterAmongUsVersion
		{
			get
			{
				return "1.3.0";
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002288 File Offset: 0x00000488
		internal static string AppVersion
		{
			get
			{
				return Application.version;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000022A0 File Offset: 0x000004A0
		internal static string AmongUsVersion
		{
			get
			{
				return DestroyableSingleton<ReferenceDataManager>.Instance.Refdata.userFacingVersion;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000022C4 File Offset: 0x000004C4
		internal static PlatformSpecificData PlatformData
		{
			get
			{
				return Constants.GetPlatformData();
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000022DC File Offset: 0x000004DC
		internal static List<PlayerControl> AllAlivePlayerControls
		{
			get
			{
				return (from pc in BAUPlugin.AllPlayerControls
				where pc.IsAlive()
				select pc).ToList<PlayerControl>();
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000012 RID: 18 RVA: 0x0000231C File Offset: 0x0000051C
		internal static DeadBody[] AllDeadBodys
		{
			get
			{
				return UnityEngine.Object.FindObjectsOfType<DeadBody>().ToArray<DeadBody>();
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002338 File Offset: 0x00000538
		internal static Vent[] AllVents
		{
			get
			{
				return UnityEngine.Object.FindObjectsOfType<Vent>();
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002354 File Offset: 0x00000554
		public override void Load()
		{
			try
			{
				foreach (ILogListener logListener in BepInEx.Logging.Logger.Listeners)
				{
					bool flag = logListener.GetType().Name.ToLower().Contains("Unity");
					if (flag)
					{
						BepInEx.Logging.Logger.Listeners.Remove(logListener);
						break;
					}
				}
				BAUPlugin.SetupConsole();
				BAUPlugin.RegisterAllMonoBehavioursInAssembly();
				GithubAPI.Connect();
				BetterDataManager.Init();
				this.LoadOptions();
				Translator.Init();
				BAUPlugin.Harmony.PatchAll();
				GameSettingMenuPatch.SetupSettings(true);
				FileChecker.Initialize();
				InstanceAttribute.RegisterAll();
				OutfitData.Init();
				bool flag2 = File.Exists(Path.Combine(BetterDataManager.filePathFolder, "better-log.txt"));
				if (flag2)
				{
					File.WriteAllText(Path.Combine(BetterDataManager.filePathFolder, "better-previous-log.txt"), File.ReadAllText(Path.Combine(BetterDataManager.filePathFolder, "better-log.txt")));
				}
				File.WriteAllText(Path.Combine(BetterDataManager.filePathFolder, "better-log.txt"), "");
				BetterAmongUs.Logger.Log("Better Among Us successfully loaded!", "Log", true, System.ConsoleColor.White, false);
				string value = string.Join(" ", BAUPlugin.SupportedAmongUsVersions);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 5);
				defaultInterpolatedStringHandler.AppendLiteral("BetterAmongUs ");
				defaultInterpolatedStringHandler.AppendFormatted(BAUPlugin.BetterAmongUsVersion);
				defaultInterpolatedStringHandler.AppendLiteral("-");
				defaultInterpolatedStringHandler.AppendFormatted("10.28.2025");
				defaultInterpolatedStringHandler.AppendLiteral(" - [");
				defaultInterpolatedStringHandler.AppendFormatted(BAUPlugin.AppVersion);
				defaultInterpolatedStringHandler.AppendLiteral(" --> ");
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral("] ");
				defaultInterpolatedStringHandler.AppendFormatted(Utils.GetPlatformName(BAUPlugin.PlatformData.Platform, false));
				BetterAmongUs.Logger.Log(defaultInterpolatedStringHandler.ToStringAndClear(), "Log", true, System.ConsoleColor.White, false);
			}
			catch (System.Exception ex)
			{
				BetterAmongUs.Logger.Error(ex, "Error", false, true);
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002580 File Offset: 0x00000780
		private static void SetupConsole()
		{
			ConsoleManager.CreateConsole();
			ConsoleManager.ConfigPreventClose.Value = true;
			bool value = ConsoleManager.ConfigConsoleEnabled.Value;
			if (value)
			{
				ConsoleManager.DetachConsole();
			}
			ConsoleManager.ConfigConsoleEnabled.Value = false;
			ConsoleManager.SetConsoleTitle("Among Us - BAU Console");
			BAUPlugin.Logger = BepInEx.Logging.Logger.CreateLogSource("com.d1gq.betteramongus");
			CustomLogListener item = new CustomLogListener();
			BepInEx.Logging.Logger.Listeners.Add(item);
			ConsoleManager.SetConsoleColor(System.ConsoleColor.Green);
			ConsoleManager.ConsoleStream.WriteLine(".--------------------------------------------------------------------------------.\r\n|  ____       _   _                 _                                  _   _     |\r\n| | __ )  ___| |_| |_ ___ _ __     / \\   _ __ ___   ___  _ __   __ _  | | | |___ |\r\n| |  _ \\ / _ \\ __| __/ _ \\ '__|   / _ \\ | '_ ` _ \\ / _ \\| '_ \\ / _` | | | | / __||\r\n| | |_) |  __/ |_| ||  __/ |     / ___ \\| | | | | | (_) | | | | (_| | | |_| \\__ \\|\r\n| |____/ \\___|\\__|\\__\\___|_|    /_/   \\_\\_| |_| |_|\\___/|_| |_|\\__, |  \\___/|___/|\r\n|                                                              |___/             |\r\n'--------------------------------------------------------------------------------'");
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002608 File Offset: 0x00000808
		private static void RegisterAllMonoBehavioursInAssembly()
		{
			foreach (Type type2 in from type in Assembly.GetExecutingAssembly().GetTypes()
			where type.IsSubclassOf(typeof(MonoBehaviour)) && !type.IsAbstract
			orderby type.Name
			select type)
			{
				try
				{
					ClassInjector.RegisterTypeInIl2Cpp(type2);
				}
				catch (System.Exception value)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
					defaultInterpolatedStringHandler.AppendLiteral("Failed to register MonoBehaviour: ");
					defaultInterpolatedStringHandler.AppendFormatted(type2.FullName);
					defaultInterpolatedStringHandler.AppendLiteral("\n");
					defaultInterpolatedStringHandler.AppendFormatted<System.Exception>(value);
					BetterAmongUs.Logger.Error(defaultInterpolatedStringHandler.ToStringAndClear(), "Error", false, true);
				}
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000017 RID: 23 RVA: 0x0000270C File Offset: 0x0000090C
		// (set) Token: 0x06000018 RID: 24 RVA: 0x00002713 File Offset: 0x00000913
		internal static ConfigEntry<bool> PrivateOnlyLobby { get; private set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000019 RID: 25 RVA: 0x0000271B File Offset: 0x0000091B
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00002722 File Offset: 0x00000922
		internal static ConfigEntry<bool> AntiCheat { get; private set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001B RID: 27 RVA: 0x0000272A File Offset: 0x0000092A
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00002731 File Offset: 0x00000931
		internal static ConfigEntry<bool> SendBetterRpc { get; private set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002739 File Offset: 0x00000939
		// (set) Token: 0x0600001E RID: 30 RVA: 0x00002740 File Offset: 0x00000940
		internal static ConfigEntry<bool> BetterNotifications { get; private set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002748 File Offset: 0x00000948
		// (set) Token: 0x06000020 RID: 32 RVA: 0x0000274F File Offset: 0x0000094F
		internal static ConfigEntry<bool> ForceOwnLanguage { get; private set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002757 File Offset: 0x00000957
		// (set) Token: 0x06000022 RID: 34 RVA: 0x0000275E File Offset: 0x0000095E
		internal static ConfigEntry<bool> ChatDarkMode { get; private set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002766 File Offset: 0x00000966
		// (set) Token: 0x06000024 RID: 36 RVA: 0x0000276D File Offset: 0x0000096D
		internal static ConfigEntry<bool> ChatInGameplay { get; private set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002775 File Offset: 0x00000975
		// (set) Token: 0x06000026 RID: 38 RVA: 0x0000277C File Offset: 0x0000097C
		internal static ConfigEntry<bool> LobbyPlayerInfo { get; private set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002784 File Offset: 0x00000984
		// (set) Token: 0x06000028 RID: 40 RVA: 0x0000278B File Offset: 0x0000098B
		internal static ConfigEntry<bool> DisableLobbyTheme { get; private set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002793 File Offset: 0x00000993
		// (set) Token: 0x0600002A RID: 42 RVA: 0x0000279A File Offset: 0x0000099A
		internal static ConfigEntry<bool> UnlockFPS { get; private set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002B RID: 43 RVA: 0x000027A2 File Offset: 0x000009A2
		// (set) Token: 0x0600002C RID: 44 RVA: 0x000027A9 File Offset: 0x000009A9
		internal static ConfigEntry<bool> ShowFPS { get; private set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002D RID: 45 RVA: 0x000027B1 File Offset: 0x000009B1
		// (set) Token: 0x0600002E RID: 46 RVA: 0x000027B8 File Offset: 0x000009B8
		internal static ConfigEntry<string> CommandPrefix { get; set; }

		// Token: 0x0600002F RID: 47 RVA: 0x000027C0 File Offset: 0x000009C0
		private void LoadOptions()
		{
			BAUPlugin.PrivateOnlyLobby = base.Config.Bind<bool>("Mod", "PrivateOnlyLobby", false, (BepInEx.Configuration.ConfigDescription)null);
			BAUPlugin.AntiCheat = base.Config.Bind<bool>("Better Options", "AntiCheat", true, (BepInEx.Configuration.ConfigDescription)null);
			BAUPlugin.SendBetterRpc = base.Config.Bind<bool>("Better Options", "SendBetterRpc", true, (BepInEx.Configuration.ConfigDescription)null);
			BAUPlugin.BetterNotifications = base.Config.Bind<bool>("Better Options", "BetterNotifications", true, (BepInEx.Configuration.ConfigDescription)null);
			BAUPlugin.ForceOwnLanguage = base.Config.Bind<bool>("Better Options", "ForceOwnLanguage", false, (BepInEx.Configuration.ConfigDescription)null);
			BAUPlugin.ChatDarkMode = base.Config.Bind<bool>("Better Options", "ChatDarkMode", true, (BepInEx.Configuration.ConfigDescription)null);
			BAUPlugin.ChatInGameplay = base.Config.Bind<bool>("Better Options", "ChatInGameplay", true, (BepInEx.Configuration.ConfigDescription)null);
			BAUPlugin.LobbyPlayerInfo = base.Config.Bind<bool>("Better Options", "LobbyPlayerInfo", true, (BepInEx.Configuration.ConfigDescription)null);
			BAUPlugin.DisableLobbyTheme = base.Config.Bind<bool>("Better Options", "DisableLobbyTheme", true, (BepInEx.Configuration.ConfigDescription)null);
			BAUPlugin.UnlockFPS = base.Config.Bind<bool>("Better Options", "UnlockFPS", false, (BepInEx.Configuration.ConfigDescription)null);
			BAUPlugin.ShowFPS = base.Config.Bind<bool>("Better Options", "ShowFPS", false, (BepInEx.Configuration.ConfigDescription)null);
			BAUPlugin.CommandPrefix = base.Config.Bind<string>("Client Options", "CommandPrefix", "/", (BepInEx.Configuration.ConfigDescription)null);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002930 File Offset: 0x00000B30
		internal static string GetDataPathToAmongUs()
		{
			return Application.persistentDataPath;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002948 File Offset: 0x00000B48
		internal static string GetGamePathToAmongUs()
		{
			return Path.GetDirectoryName(Application.dataPath) ?? Application.dataPath;
		}

		// Token: 0x04000012 RID: 18
		internal static UserData MyData = UserData.AllUsers.First<UserData>();

		// Token: 0x04000013 RID: 19
		internal static string[] SupportedAmongUsVersions = new string[]
		{
			"2025.10.14"
		};

		// Token: 0x04000014 RID: 20
		internal static List<PlayerControl> AllPlayerControls = new List<PlayerControl>();

		// Token: 0x04000015 RID: 21
		internal static ManualLogSource Logger;
	}
}
