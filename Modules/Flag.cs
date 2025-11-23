using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BetterAmongUs.Modules
{
	// Token: 0x02000055 RID: 85
	
	
	internal static class Flag
	{
		// Token: 0x060001B3 RID: 435 RVA: 0x0000E74C File Offset: 0x0000C94C
		internal static void Run(Action action, string type, bool firstrun = false)
		{
			bool flag = Flag.oneTimeList.Contains(type) || (firstrun && !Flag.firstRunList.Contains(type));
			if (flag)
			{
				bool flag2 = !Flag.firstRunList.Contains(type);
				if (flag2)
				{
					Flag.firstRunList.Add(type);
				}
				Flag.oneTimeList.Remove(type);
				action();
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000E7B8 File Offset: 0x0000C9B8
		internal static void NewFlag(string type)
		{
			bool flag = !Flag.oneTimeList.Contains(type);
			if (flag)
			{
				Flag.oneTimeList.Add(type);
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000E7E6 File Offset: 0x0000C9E6
		internal static void DeleteFlag(string type)
		{
			Flag.oneTimeList.Remove(type);
		}

		// Token: 0x040000F2 RID: 242
		private static readonly List<string> oneTimeList = new List<string>();

		// Token: 0x040000F3 RID: 243
		private static readonly List<string> firstRunList = new List<string>();
	}
}
