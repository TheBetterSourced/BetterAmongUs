using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Commands
{
	// Token: 0x020000E8 RID: 232
	
	
	[RegisterCommand]
	internal class HelpCommand : BaseCommand
	{
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x0001FF68 File Offset: 0x0001E168
		internal override string Name
		{
			get
			{
				return "help";
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x0001FF80 File Offset: 0x0001E180
		internal override string Description
		{
			get
			{
				return "Get help with commands";
			}
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0001FF97 File Offset: 0x0001E197
		internal override void Run()
		{
			BaseCommand.CommandResultText("Welcome to <color=#0dff00>♻BetterAmongUs♻</color> This mod enhances your gameplay experience with a variety of exciting features.\nExplore the pause menu to access more options and better settings tailored to your needs.\nFor a full list of available commands, use the `/commands` command.\n\nOur features include: \n- Built-in Client-Sided Anti-Cheat: Enjoy a fair game with our anti-cheat system that detects and prevents unauthorized actions.\n- Host Enhancements: Gain additional control as a host with improved options and settings.\n- Better Options: Customize your game with a range of new and improved settings.\n- Commands: Utilize a variety of commands to manage and enhance your gameplay.\n- Client Improvements: Experience smoother and more efficient gameplay with our client-side enhancements.\nStay tuned for more exciting features and improvements coming your way!", false);
		}
	}
}
