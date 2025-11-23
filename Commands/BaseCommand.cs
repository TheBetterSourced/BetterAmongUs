using System;
using System.Linq;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Commands
{
	// Token: 0x020000E3 RID: 227
	
	
	internal abstract class BaseCommand
	{
		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x0001FA5C File Offset: 0x0001DC5C
		internal virtual CommandType Type
		{
			get
			{
				return CommandType.Normal;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x0001FA70 File Offset: 0x0001DC70
		internal string[] Names
		{
			get
			{
				return this.ShortNames.Concat(new string[]
				{
					this.Name
				}).ToArray<string>();
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000554 RID: 1364
		internal abstract string Name { get; }

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x0001FAA4 File Offset: 0x0001DCA4
		internal virtual string[] ShortNames
		{
			get
			{
				return Array.Empty<string>();
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000556 RID: 1366
		internal abstract string Description { get; }

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x0001FABB File Offset: 0x0001DCBB
		// (set) Token: 0x06000558 RID: 1368 RVA: 0x0001FAC3 File Offset: 0x0001DCC3
		internal BaseArgument[] Arguments { get; set; } = Array.Empty<BaseArgument>();

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x0001FACC File Offset: 0x0001DCCC
		// (set) Token: 0x0600055A RID: 1370 RVA: 0x0001FAD4 File Offset: 0x0001DCD4
		internal virtual bool SetChatTimer { get; set; }

		// Token: 0x0600055B RID: 1371 RVA: 0x0001FAE0 File Offset: 0x0001DCE0
		internal virtual bool ShowCommand()
		{
			return true;
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x0001FAF4 File Offset: 0x0001DCF4
		internal virtual bool ShowSuggestion()
		{
			return this.ShowCommand();
		}

		// Token: 0x0600055D RID: 1373
		internal abstract void Run();

		// Token: 0x0600055E RID: 1374 RVA: 0x0001FB0C File Offset: 0x0001DD0C
		internal static string CommandResultText(string text, bool onlyGetStr = false)
		{
			bool flag = !onlyGetStr;
			if (flag)
			{
				Utils.AddChatPrivate(text, "", false);
			}
			return text;
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x0001FB38 File Offset: 0x0001DD38
		internal static string CommandErrorText(string error, bool onlyGetStr = false)
		{
			string str = "<color=#f50000><size=150%><b>Error:</b></size></color>";
			bool flag = !onlyGetStr;
			if (flag)
			{
				Utils.AddChatPrivate("<color=#730000>" + str + "\n" + error, "", false);
			}
			return "<color=#730000>" + str + "\n" + error;
		}

		// Token: 0x0400019D RID: 413
		internal static readonly BaseCommand[] allCommands = StaticInstanceAttribute<BaseCommand>.Instances.ToArray<BaseCommand>();
	}
}
