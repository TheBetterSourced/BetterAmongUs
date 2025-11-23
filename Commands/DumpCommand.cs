using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using BetterAmongUs.Data;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Modules;

namespace BetterAmongUs.Commands
{
	// Token: 0x020000E6 RID: 230
	
	
	[RegisterCommand]
	internal class DumpCommand : BaseCommand
	{
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x0001FC6C File Offset: 0x0001DE6C
		internal override string Name
		{
			get
			{
				return "dump";
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x0001FC84 File Offset: 0x0001DE84
		internal override string Description
		{
			get
			{
				return "Dump the entire log to the user's desktop";
			}
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0001FC9C File Offset: 0x0001DE9C
		internal override bool ShowCommand()
		{
			return !GameState.IsInGamePlay || GameState.IsDev;
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x0001FCC0 File Offset: 0x0001DEC0
		internal override void Run()
		{
			bool flag = GameState.IsInGamePlay && !GameState.IsDev;
			if (!flag)
			{
				string text = File.ReadAllText(Path.Combine(BetterDataManager.filePathFolder, "better-log.txt"));
				string text2 = string.Empty;
				foreach (string text3 in text.Split(new string[]
				{
					Environment.NewLine
				}, StringSplitOptions.None))
				{
					bool flag2 = text3.Contains("[PrivateLog]");
					if (flag2)
					{
						string[] array2 = new string[7];
						array2[0] = text2;
						array2[1] = text3.Split(':', StringSplitOptions.None)[0];
						array2[2] = ":";
						array2[3] = text3.Split(':', StringSplitOptions.None)[1].Replace("[PrivateLog]", "");
						array2[4] = ": ";
						int num = 5;
						string text4 = text3.Split(':', StringSplitOptions.None)[2];
						array2[num] = Encryptor.Decrypt(text4.Substring(1, text4.Length - 1));
						array2[6] = "\n";
						text2 = string.Concat(array2);
					}
					else
					{
						text2 = text2 + text3 + "\n";
					}
				}
				string text5 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "BetterLogs");
				bool flag3 = !Directory.Exists(text5);
				if (flag3)
				{
					Directory.CreateDirectory(text5);
				}
				string path = string.Concat(new string[]
				{
					"log-",
					BAUPlugin.GetVersionText(false).Replace(' ', '-').ToLower(),
					"-",
					DateTime.Now.ToString("yyyy.MM.dd-HH.mm.ss"),
					".log"
				});
				string text6 = Path.Combine(text5, path);
				File.WriteAllText(text6, text2);
				Process.Start(new ProcessStartInfo
				{
					FileName = text5,
					UseShellExecute = true,
					Verb = "open"
				});
				Process.Start(new ProcessStartInfo
				{
					FileName = text6,
					UseShellExecute = true,
					Verb = "open"
				});
				BaseCommand.CommandResultText("Dump logs at <color=#b1b1b1>'" + text6 + "'</color>", false);
			}
		}
	}
}
