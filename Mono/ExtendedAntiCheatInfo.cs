using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BetterAmongUs.Mono
{
	// Token: 0x0200004A RID: 74
	
	
	internal class ExtendedAntiCheatInfo
	{
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600013F RID: 319 RVA: 0x0000B4FF File Offset: 0x000096FF
		// (set) Token: 0x06000140 RID: 320 RVA: 0x0000B507 File Offset: 0x00009707
		internal bool BannedByAntiCheat { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000141 RID: 321 RVA: 0x0000B510 File Offset: 0x00009710
		// (set) Token: 0x06000142 RID: 322 RVA: 0x0000B518 File Offset: 0x00009718
		internal List<string> AUMChats { get; set; } = new List<string>();

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000143 RID: 323 RVA: 0x0000B521 File Offset: 0x00009721
		// (set) Token: 0x06000144 RID: 324 RVA: 0x0000B529 File Offset: 0x00009729
		internal int RPCSentPS { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000145 RID: 325 RVA: 0x0000B532 File Offset: 0x00009732
		// (set) Token: 0x06000146 RID: 326 RVA: 0x0000B53A File Offset: 0x0000973A
		internal int TimesAttemptedKilled { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000147 RID: 327 RVA: 0x0000B543 File Offset: 0x00009743
		// (set) Token: 0x06000148 RID: 328 RVA: 0x0000B54B File Offset: 0x0000974B
		internal int OpenSabotageNum { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000149 RID: 329 RVA: 0x0000B554 File Offset: 0x00009754
		internal bool IsFixingPanelSabotage
		{
			get
			{
				return this.OpenSabotageNum != 0;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600014A RID: 330 RVA: 0x0000B56F File Offset: 0x0000976F
		// (set) Token: 0x0600014B RID: 331 RVA: 0x0000B577 File Offset: 0x00009777
		internal float TimeSinceLastTask { get; set; } = 5f;

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600014C RID: 332 RVA: 0x0000B580 File Offset: 0x00009780
		// (set) Token: 0x0600014D RID: 333 RVA: 0x0000B588 File Offset: 0x00009788
		internal uint LastTaskId { get; set; } = 999U;

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600014E RID: 334 RVA: 0x0000B591 File Offset: 0x00009791
		// (set) Token: 0x0600014F RID: 335 RVA: 0x0000B599 File Offset: 0x00009799
		internal bool HasSetName { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000150 RID: 336 RVA: 0x0000B5A2 File Offset: 0x000097A2
		// (set) Token: 0x06000151 RID: 337 RVA: 0x0000B5AA File Offset: 0x000097AA
		internal bool HasSetLevel { get; set; }

		// Token: 0x040000B4 RID: 180
		internal const int MAX_RPC_SENT = 50;
	}
}
