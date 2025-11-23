using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Modules;

namespace BetterAmongUs.Commands
{
	// Token: 0x020000E9 RID: 233
	
	
	[RegisterCommand]
	internal class KickCommand : BaseCommand
	{
		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x0001FFB0 File Offset: 0x0001E1B0
		internal override string Name
		{
			get
			{
				return "kick";
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x0001FFC8 File Offset: 0x0001E1C8
		internal override string Description
		{
			get
			{
				return "Kick a player from the game";
			}
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0001FFE0 File Offset: 0x0001E1E0
		public KickCommand()
		{
			this.playerArgument = new PlayerArgument(this, "{player}");
			this.boolArgument = new BoolArgument(this, "{ban}");
			base.Arguments = new BaseArgument[]
			{
				this.playerArgument,
				this.boolArgument
			};
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x00020036 File Offset: 0x0001E236
		private PlayerArgument playerArgument { get; }

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x0002003E File Offset: 0x0001E23E
		private BoolArgument boolArgument { get; }

		// Token: 0x06000578 RID: 1400 RVA: 0x00020048 File Offset: 0x0001E248
		internal override bool ShowCommand()
		{
			return GameState.IsHost;
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00020060 File Offset: 0x0001E260
		internal override void Run()
		{
			PlayerControl playerControl = this.playerArgument.TryGetTarget();
			bool? @bool = this.boolArgument.GetBool();
			bool flag = playerControl != null && @bool != null && !playerControl.IsHost();
			if (flag)
			{
				playerControl.Kick(@bool.Value, "", false, false, false);
			}
		}
	}
}
