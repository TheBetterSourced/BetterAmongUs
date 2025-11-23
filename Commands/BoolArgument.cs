using System;
using System.Runtime.CompilerServices;

namespace BetterAmongUs.Commands
{
	// Token: 0x020000E4 RID: 228
	
	
	internal class BoolArgument : BaseArgument
	{
		// Token: 0x06000562 RID: 1378 RVA: 0x0001FBAD File Offset: 0x0001DDAD
		public BoolArgument(BaseCommand command, string argInfo = "{bool}") : base(command, argInfo)
		{
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x0001FBBC File Offset: 0x0001DDBC
		protected override string[] ArgSuggestions
		{
			get
			{
				return new string[]
				{
					"true",
					"false"
				};
			}
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0001FBE4 File Offset: 0x0001DDE4
		internal bool? GetBool()
		{
			bool flag = base.Arg.ToLower() == "true";
			bool? result;
			if (flag)
			{
				result = new bool?(true);
			}
			else
			{
				string text = base.Arg.ToLower();
				bool flag2 = text == "false" || (text != null && text.Length == 0);
				bool flag3 = flag2;
				if (flag3)
				{
					result = new bool?(false);
				}
				else
				{
					BaseCommand.CommandErrorText("Invalid Syntax!", false);
					result = null;
				}
			}
			return result;
		}
	}
}
