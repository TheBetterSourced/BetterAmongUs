using System;
using System.Linq;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;

namespace BetterAmongUs.Commands
{
	// Token: 0x020000EB RID: 235
	
	
	internal class PlayerArgument : BaseArgument
	{
		// Token: 0x06000580 RID: 1408 RVA: 0x0002035D File Offset: 0x0001E55D
		public PlayerArgument(BaseCommand command, string argInfo = "{player}") : base(command, argInfo)
		{
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x0002036C File Offset: 0x0001E56C
		protected override string[] ArgSuggestions
		{
			get
			{
				return (from pc in BAUPlugin.AllPlayerControls
				orderby (!pc.IsLocalPlayer()) ? 1 : 0
				select pc.Data.PlayerName.Replace(' ', '_')).ToArray<string>();
			}
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x000203D0 File Offset: 0x0001E5D0
		internal PlayerControl TryGetTarget()
		{
			PlayerControl playerControl = BAUPlugin.AllPlayerControls.FirstOrDefault((PlayerControl pc) => pc.Data.PlayerName.ToLower().Replace(' ', '_') == base.Arg.ToLower());
			bool flag = playerControl == null;
			if (flag)
			{
				BaseCommand.CommandErrorText("Player not found!", false);
			}
			return playerControl;
		}
	}
}
