using System;
using System.Runtime.CompilerServices;
using BepInEx.Logging;

namespace BetterAmongUs
{
	// Token: 0x02000008 RID: 8
	internal class CustomLogListener : ILogListener, IDisposable
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000029B3 File Offset: 0x00000BB3
		// (set) Token: 0x06000035 RID: 53 RVA: 0x000029BB File Offset: 0x00000BBB
		public LogLevel LogLevelFilter { get; set; } = (LogLevel)22;

		// Token: 0x06000036 RID: 54 RVA: 0x000029C4 File Offset: 0x00000BC4
		
		public void LogEvent(object sender, LogEventArgs eventArgs)
		{
			bool flag = eventArgs.Source.SourceName.ToLower().Contains("unity") || eventArgs.Source.SourceName.ToLower().Contains("betteramongus");
			if (!flag)
			{
				LogLevel level = eventArgs.Level;
				bool flag2 = level == (LogLevel)16;
				bool flag3 = flag2;
				if (flag3)
				{
					Logger.Log(eventArgs.Data.ToString(), "BepInEx." + eventArgs.Source.SourceName, false, System.ConsoleColor.White, false);
				}
				else
				{
					bool flag4 = eventArgs.Level == (LogLevel)4;
					if (flag4)
					{
						Logger.Warning(eventArgs.Data.ToString(), "BepInEx." + eventArgs.Source.SourceName, false, false);
					}
					else
					{
						level = eventArgs.Level;
						flag2 = ((int)level - 1 <= 1);
						bool flag5 = flag2;
						if (flag5)
						{
							Logger.Error(eventArgs.Data.ToString(), "BepInEx." + eventArgs.Source.SourceName, false, false);
						}
					}
				}
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002AD0 File Offset: 0x00000CD0
		public void Dispose()
		{
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002AD3 File Offset: 0x00000CD3
		public void Flush()
		{
		}
	}
}
