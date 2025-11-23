using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using BetterAmongUs.Data.Json;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Structs;

namespace BetterAmongUs.Data
{
	// Token: 0x020000CD RID: 205
	
	
	internal class BetterDataManager
	{
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x0001D310 File Offset: 0x0001B510
		private static string[] Paths
		{
			get
			{
				return new string[]
				{
					BetterDataManager.banPlayerListFile,
					BetterDataManager.banNameListFile,
					BetterDataManager.banWordListFile
				};
			}
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0001D340 File Offset: 0x0001B540
		internal static string GetFilePath(string name)
		{
			return Path.Combine(BAUPlugin.GetDataPathToAmongUs(), name + ".json");
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0001D368 File Offset: 0x0001B568
		internal static void Init()
		{
			BetterDataManager.BetterDataFile.Init();
			BetterDataManager.BetterGameSettingsFile.Init();
			foreach (string path in BetterDataManager.Paths)
			{
				bool flag = !File.Exists(path);
				if (flag)
				{
					string directoryName = Path.GetDirectoryName(path);
					bool flag2 = !Directory.Exists(directoryName);
					if (flag2)
					{
						Directory.CreateDirectory(directoryName);
					}
					File.CreateText(path).Close();
				}
			}
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x0001D3E4 File Offset: 0x0001B5E4
		internal static void SaveSetting(int id, object input)
		{
			BetterDataManager.BetterGameSettingsFile.Settings[id] = input;
			BetterDataManager.BetterGameSettingsFile.Save();
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0001D404 File Offset: 0x0001B604
		
		internal static bool CanLoadSetting<T>(int id)
		{
			object obj;
			return BetterDataManager.BetterGameSettingsFile.Settings.TryGetValue(id, out obj) && obj is T;
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0001D438 File Offset: 0x0001B638
		internal static T LoadSetting< T>(int id, T Default = default(T))
		{
			object obj;
			bool flag = BetterDataManager.BetterGameSettingsFile.Settings.TryGetValue(id, out obj) && obj is T;
			T result;
			if (flag)
			{
				result = (T)((object)obj);
			}
			else
			{
				BetterDataManager.SaveSetting(id, Default);
				result = Default;
			}
			return result;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0001D488 File Offset: 0x0001B688
		internal static void AddToBanList(string friendCode = "", string hashPUID = "")
		{
			bool flag = !string.IsNullOrEmpty(friendCode) || !string.IsNullOrEmpty(hashPUID);
			if (flag)
			{
				string newText = string.Empty;
				bool flag2 = !string.IsNullOrEmpty(friendCode);
				if (flag2)
				{
					newText = friendCode;
				}
				bool flag3 = !string.IsNullOrEmpty(hashPUID);
				if (flag3)
				{
					bool flag4 = !string.IsNullOrEmpty(newText);
					if (flag4)
					{
						newText += ", ";
					}
					newText += hashPUID.GetHashStr();
				}
				bool flag5 = !File.Exists(BetterDataManager.banPlayerListFile) || !File.ReadLines(BetterDataManager.banPlayerListFile).Any((string line) => line.Equals(newText));
				if (flag5)
				{
					File.AppendAllText(BetterDataManager.banPlayerListFile, Environment.NewLine + newText);
				}
			}
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0001D57C File Offset: 0x0001B77C
		internal static bool RemovePlayer(string identifier)
		{
			identifier = identifier.Replace(' ', '_');
			bool flag = false;
			foreach (UserInfo userInfo in BetterDataManager.BetterDataFile.CheatData.ToArray<UserInfo>())
			{
				bool flag2 = userInfo.PlayerName.Replace(' ', '_') == identifier || userInfo.HashPuid == identifier || userInfo.FriendCode == identifier;
				if (flag2)
				{
					BetterDataManager.BetterDataFile.CheatData.Remove(userInfo);
					flag = true;
				}
			}
			foreach (UserInfo userInfo2 in BetterDataManager.BetterDataFile.SickoData.ToArray<UserInfo>())
			{
				bool flag3 = userInfo2.PlayerName.Replace(' ', '_') == identifier || userInfo2.HashPuid == identifier || userInfo2.FriendCode == identifier;
				if (flag3)
				{
					BetterDataManager.BetterDataFile.SickoData.Remove(userInfo2);
					flag = true;
				}
			}
			foreach (UserInfo userInfo3 in BetterDataManager.BetterDataFile.AUMData.ToArray<UserInfo>())
			{
				bool flag4 = userInfo3.PlayerName.Replace(' ', '_') == identifier || userInfo3.HashPuid == identifier || userInfo3.FriendCode == identifier;
				if (flag4)
				{
					BetterDataManager.BetterDataFile.AUMData.Remove(userInfo3);
					flag = true;
				}
			}
			foreach (UserInfo userInfo4 in BetterDataManager.BetterDataFile.KNData.ToArray<UserInfo>())
			{
				bool flag5 = userInfo4.PlayerName.Replace(' ', '_') == identifier || userInfo4.HashPuid == identifier || userInfo4.FriendCode == identifier;
				if (flag5)
				{
					BetterDataManager.BetterDataFile.KNData.Remove(userInfo4);
					flag = true;
				}
			}
			bool flag6 = flag;
			if (flag6)
			{
				BetterDataManager.BetterDataFile.Save();
			}
			return flag;
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0001D7AC File Offset: 0x0001B9AC
		internal static void ClearCheatData()
		{
			BetterDataManager.BetterDataFile.CheatData.Clear();
			BetterDataManager.BetterDataFile.SickoData.Clear();
			BetterDataManager.BetterDataFile.AUMData.Clear();
			BetterDataManager.BetterDataFile.KNData.Clear();
			BetterDataManager.BetterDataFile.Save();
		}

		// Token: 0x04000163 RID: 355
		internal static BetterDataFile BetterDataFile = new BetterDataFile();

		// Token: 0x04000164 RID: 356
		internal static BetterGameSettingsFile BetterGameSettingsFile = new BetterGameSettingsFile();

		// Token: 0x04000165 RID: 357
		internal static string dataPathOLD = BetterDataManager.GetFilePath("BetterData");

		// Token: 0x04000166 RID: 358
		internal static string dataPath = BetterDataManager.GetFilePath("BetterDataV2");

		// Token: 0x04000167 RID: 359
		internal static string filePathFolder = Path.Combine(BAUPlugin.GetGamePathToAmongUs(), "Better_Data");

		// Token: 0x04000168 RID: 360
		internal static string filePathFolderSaveInfo = Path.Combine(BetterDataManager.filePathFolder, "SaveInfo");

		// Token: 0x04000169 RID: 361
		internal static string filePathFolderSettings = Path.Combine(BetterDataManager.filePathFolder, "Settings");

		// Token: 0x0400016A RID: 362
		internal static string filePathFolderReplays = Path.Combine(BetterDataManager.filePathFolder, "Replays");

		// Token: 0x0400016B RID: 363
		internal static string SettingsFileOld = Path.Combine(BetterDataManager.filePathFolderSettings, "Preset.json");

		// Token: 0x0400016C RID: 364
		internal static string SettingsFile = Path.Combine(BetterDataManager.filePathFolderSettings, "Settings.dat");

		// Token: 0x0400016D RID: 365
		internal static string banPlayerListFile = Path.Combine(BetterDataManager.filePathFolderSaveInfo, "BanPlayerList.txt");

		// Token: 0x0400016E RID: 366
		internal static string banNameListFile = Path.Combine(BetterDataManager.filePathFolderSaveInfo, "BanNameList.txt");

		// Token: 0x0400016F RID: 367
		internal static string banWordListFile = Path.Combine(BetterDataManager.filePathFolderSaveInfo, "BanWordList.txt");
	}
}
