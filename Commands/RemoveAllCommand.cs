using System;
using System.Runtime.CompilerServices;
using BetterAmongUs.Data;
using BetterAmongUs.Helpers;
using BetterAmongUs.Items.Attributes;

namespace BetterAmongUs.Commands
{
	// Token: 0x020000EE RID: 238
	
	
	[RegisterCommand]
	internal class RemoveAllCommand : BaseCommand
	{
		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x00020AD8 File Offset: 0x0001ECD8
		internal override string Name
		{
			get
			{
				return "removeall";
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x00020AF0 File Offset: 0x0001ECF0
		internal override string Description
		{
			get
			{
				return "Remove all players from local <color=#4f92ff>Anti-Cheat</color> data";
			}
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00020B07 File Offset: 0x0001ED07
		internal override void Run()
		{
			BetterDataManager.ClearCheatData();
			Utils.AddChatPrivate("All data successfully removed from local <color=#4f92ff>Anti-Cheat</color>!", "", false);
		}
	}
}
