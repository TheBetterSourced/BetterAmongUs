using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Items.Attributes;
using BetterAmongUs.Modules;

namespace BetterAmongUs.Commands
{
	// Token: 0x020000E7 RID: 231
	
	
	[RegisterCommand]
	internal class EndGameCommand : BaseCommand
	{
		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x0001FEF4 File Offset: 0x0001E0F4
		internal override string Name
		{
			get
			{
				return "endgame";
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x0001FF0C File Offset: 0x0001E10C
		internal override string Description
		{
			get
			{
				return "Force end the game";
			}
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0001FF24 File Offset: 0x0001E124
		internal override bool ShowCommand()
		{
			return GameState.IsHost && !GameState.IsLobby && !GameState.IsFreePlay;
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0001FF4F File Offset: 0x0001E14F
		internal override void Run()
		{
			GameManager.Instance.RpcEndGame((GameOverReason)5, false);
		}
	}
}
