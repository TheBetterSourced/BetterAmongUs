using System;
using System.Linq;
using System.Runtime.CompilerServices;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Commands
{
	// Token: 0x020000E1 RID: 225
	
	
	[RegisterCommand]
	internal class AllCommandsCommand : BaseCommand
	{
		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x0001F588 File Offset: 0x0001D788
		internal override string Name
		{
			get
			{
				return "commands";
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x0001F5A0 File Offset: 0x0001D7A0
		internal override string Description
		{
			get
			{
				return "Get information about all commands";
			}
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0001F5B8 File Offset: 0x0001D7B8
		internal override void Run()
		{
			BaseCommand[] array = (from cmd in BaseCommand.allCommands
			where cmd.Type == CommandType.Normal && cmd.ShowCommand()
			select cmd).ToArray<BaseCommand>();
			BaseCommand[] array2 = (from cmd in BaseCommand.allCommands
			where cmd.Type == CommandType.Sponsor && cmd.ShowCommand()
			select cmd).ToArray<BaseCommand>();
			BaseCommand[] array3 = (from cmd in BaseCommand.allCommands
			where cmd.Type == CommandType.Debug && cmd.ShowCommand()
			select cmd).ToArray<BaseCommand>();
			string text = "<color=#858585>┌──────── </color>";
			string value = "<color=#858585>├ </color>";
			string str = "<color=#858585>└──────── </color>";
			string text2 = "<color=#00751f><b><size=150%>Command List</size></b></color>\n" + text;
			bool flag = array.Length != 0;
			if (flag)
			{
				for (int i = 0; i < array.Length; i++)
				{
					bool flag2 = i < array.Length;
					if (flag2)
					{
						string str2 = text2;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(73, 4);
						defaultInterpolatedStringHandler.AppendLiteral("\n");
						defaultInterpolatedStringHandler.AppendFormatted(value);
						defaultInterpolatedStringHandler.AppendLiteral("<color=#e0b700><b>");
						defaultInterpolatedStringHandler.AppendFormatted(BAUPlugin.CommandPrefix.Value);
						defaultInterpolatedStringHandler.AppendFormatted(array[i].Name);
						defaultInterpolatedStringHandler.AppendLiteral("</b></color> <size=65%><color=#735e00>");
						defaultInterpolatedStringHandler.AppendFormatted(array[i].Description);
						defaultInterpolatedStringHandler.AppendLiteral(".</color></size>");
						text2 = str2 + defaultInterpolatedStringHandler.ToStringAndClear();
					}
				}
			}
			bool flag3 = BAUPlugin.MyData.IsSponsor() && array2.Length != 0;
			if (flag3)
			{
				text2 = text2 + "\n" + str + "\n";
				text2 = text2 + "<color=#00751f><b><size=150%>Sponsor Command List</size></b></color>\n" + text;
				for (int j = 0; j < array2.Length; j++)
				{
					bool flag4 = j < array2.Length;
					if (flag4)
					{
						string str3 = text2;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(73, 4);
						defaultInterpolatedStringHandler2.AppendLiteral("\n");
						defaultInterpolatedStringHandler2.AppendFormatted(value);
						defaultInterpolatedStringHandler2.AppendLiteral("<color=#e0b700><b>");
						defaultInterpolatedStringHandler2.AppendFormatted(BAUPlugin.CommandPrefix.Value);
						defaultInterpolatedStringHandler2.AppendFormatted(array2[j].Name);
						defaultInterpolatedStringHandler2.AppendLiteral("</b></color> <size=65%><color=#735e00>");
						defaultInterpolatedStringHandler2.AppendFormatted(array2[j].Description);
						defaultInterpolatedStringHandler2.AppendLiteral(".</color></size>");
						text2 = str3 + defaultInterpolatedStringHandler2.ToStringAndClear();
					}
				}
			}
			bool flag5 = BAUPlugin.MyData.IsDev() && array3.Length != 0;
			if (flag5)
			{
				text2 = text2 + "\n" + str + "\n";
				text2 = text2 + "<color=#00751f><b><size=150%>Debug Command List</size></b></color>\n" + text;
				for (int k = 0; k < array3.Length; k++)
				{
					bool flag6 = k < array3.Length;
					if (flag6)
					{
						string str4 = text2;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(73, 4);
						defaultInterpolatedStringHandler3.AppendLiteral("\n");
						defaultInterpolatedStringHandler3.AppendFormatted(value);
						defaultInterpolatedStringHandler3.AppendLiteral("<color=#e0b700><b>");
						defaultInterpolatedStringHandler3.AppendFormatted(BAUPlugin.CommandPrefix.Value);
						defaultInterpolatedStringHandler3.AppendFormatted(array3[k].Name);
						defaultInterpolatedStringHandler3.AppendLiteral("</b></color> <size=65%><color=#735e00>");
						defaultInterpolatedStringHandler3.AppendFormatted(array3[k].Description);
						defaultInterpolatedStringHandler3.AppendLiteral(".</color></size>");
						text2 = str4 + defaultInterpolatedStringHandler3.ToStringAndClear();
					}
				}
			}
			text2 = text2 + "\n" + str;
			BaseCommand.CommandResultText(text2, false);
		}
	}
}
