using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Commands
{
	// Token: 0x020000F2 RID: 242
	
	
	[RegisterCommand]
	internal class TestCommand : BaseCommand
	{
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x00020D54 File Offset: 0x0001EF54
		internal override CommandType Type
		{
			get
			{
				return CommandType.Debug;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x00020D68 File Offset: 0x0001EF68
		internal override string Name
		{
			get
			{
				return "test";
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x00020D80 File Offset: 0x0001EF80
		internal override string Description
		{
			get
			{
				return "Test Command";
			}
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00020D97 File Offset: 0x0001EF97
		internal override void Run()
		{
		}
	}
}
