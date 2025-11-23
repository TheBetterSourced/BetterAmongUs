using System;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BetterAmongUs.Commands
{
	// Token: 0x020000E2 RID: 226
	
	
	internal abstract class BaseArgument
	{
		// Token: 0x06000548 RID: 1352 RVA: 0x0001F974 File Offset: 0x0001DB74
		protected BaseArgument(BaseCommand command, string argInfo)
		{
			this.Command = command;
			this.ArgInfo = argInfo;
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x0001F9C7 File Offset: 0x0001DBC7
		internal BaseCommand Command { get; }

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x0001F9CF File Offset: 0x0001DBCF
		internal string ArgInfo { get; }

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x0001F9D7 File Offset: 0x0001DBD7
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x0001F9DF File Offset: 0x0001DBDF
		internal string Arg { get; set; } = string.Empty;

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x0001F9E8 File Offset: 0x0001DBE8
		protected virtual string[] ArgSuggestions
		{
			get
			{
				return this.GetArgSuggestions();
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x0001FA05 File Offset: 0x0001DC05
		// (set) Token: 0x0600054F RID: 1359 RVA: 0x0001FA0D File Offset: 0x0001DC0D
		internal Func<string[]> GetArgSuggestions { get; set; } = () => Array.Empty<string>();

		// Token: 0x06000550 RID: 1360 RVA: 0x0001FA18 File Offset: 0x0001DC18
		internal string GetClosestSuggestion()
		{
			return this.ArgSuggestions.FirstOrDefault((string name) => name.StartsWith(this.Arg, StringComparison.OrdinalIgnoreCase)) ?? string.Empty;
		}
	}
}
