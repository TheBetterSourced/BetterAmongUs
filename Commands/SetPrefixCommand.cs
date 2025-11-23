using System;
using System.Linq;
using System.Runtime.CompilerServices;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Commands
{
	// Token: 0x020000F0 RID: 240
	
	
	[RegisterCommand]
	internal class SetPrefixCommand : BaseCommand
	{
		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x00020C30 File Offset: 0x0001EE30
		internal override string Name
		{
			get
			{
				return "setprefix";
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x00020C48 File Offset: 0x0001EE48
		internal override string Description
		{
			get
			{
				return "Set command prefix";
			}
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x00020C5F File Offset: 0x0001EE5F
		internal SetPrefixCommand()
		{
			this.prefixArgument = new StringArgument(this, "{prefix}");
			base.Arguments = new BaseArgument[]
			{
				this.prefixArgument
			};
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x00020C90 File Offset: 0x0001EE90
		private StringArgument prefixArgument { get; }

		// Token: 0x0600059A RID: 1434 RVA: 0x00020C98 File Offset: 0x0001EE98
		internal override void Run()
		{
			string value = BAUPlugin.CommandPrefix.Value;
			string value2 = this.prefixArgument.Arg.ToCharArray().First<char>().ToString();
			bool flag = !string.IsNullOrEmpty(value2);
			if (flag)
			{
				BAUPlugin.CommandPrefix.Value = value2;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(62, 2);
				defaultInterpolatedStringHandler.AppendLiteral("Command prefix set from <#c1c100>");
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral("</color> to <#c1c100>");
				defaultInterpolatedStringHandler.AppendFormatted(value2);
				defaultInterpolatedStringHandler.AppendLiteral("</color>");
				BaseCommand.CommandResultText(defaultInterpolatedStringHandler.ToStringAndClear(), false);
			}
			else
			{
				BaseCommand.CommandErrorText("Invalid Syntax!", false);
			}
		}
	}
}
