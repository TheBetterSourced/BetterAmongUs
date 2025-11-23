using System;
using System.Linq;
using System.Runtime.CompilerServices;
using BetterAmongUs.Data;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Items.Structs;

namespace BetterAmongUs.Commands
{
	// Token: 0x020000EF RID: 239
	
	
	[RegisterCommand]
	internal class RemovePlayerCommand : BaseCommand
	{
		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x00020B2C File Offset: 0x0001ED2C
		internal override string Name
		{
			get
			{
				return "removeplayer";
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x00020B44 File Offset: 0x0001ED44
		internal override string Description
		{
			get
			{
				return "Remove player from local <color=#4f92ff>Anti-Cheat</color> data";
			}
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00020B5C File Offset: 0x0001ED5C
		public RemovePlayerCommand()
		{
			StringArgument stringArgument = new StringArgument(this, "{identifier}");
			stringArgument.GetArgSuggestions = (() => BetterDataManager.BetterDataFile.AllCheatData.SelectMany((UserInfo info) => new string[]
			{
				info.HashPuid.Replace(' ', '_'),
				info.FriendCode.Replace(' ', '_'),
				info.PlayerName.Replace(' ', '_')
			}).ToArray<string>());
			this.identifierArgument = stringArgument;
			base.Arguments = new BaseArgument[]
			{
				this.identifierArgument
			};
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x00020BC0 File Offset: 0x0001EDC0
		private StringArgument identifierArgument { get; }

		// Token: 0x06000595 RID: 1429 RVA: 0x00020BC8 File Offset: 0x0001EDC8
		internal override void Run()
		{
			bool flag = BetterDataManager.RemovePlayer(this.identifierArgument.Arg);
			if (flag)
			{
				Utils.AddChatPrivate(this.identifierArgument.Arg + " successfully removed from local <color=#4f92ff>Anti-Cheat</color> data!", "", false);
			}
			else
			{
				Utils.AddChatPrivate(this.identifierArgument.Arg + " Could not find player data from identifier", "", false);
			}
		}
	}
}
