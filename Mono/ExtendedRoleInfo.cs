using System;
using AmongUs.GameOptions;

namespace BetterAmongUs.Mono
{
	// Token: 0x0200004D RID: 77
	internal class ExtendedRoleInfo
	{
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000175 RID: 373 RVA: 0x0000B9D1 File Offset: 0x00009BD1
		// (set) Token: 0x06000176 RID: 374 RVA: 0x0000B9D9 File Offset: 0x00009BD9
		internal int Kills { get; set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000177 RID: 375 RVA: 0x0000B9E2 File Offset: 0x00009BE2
		// (set) Token: 0x06000178 RID: 376 RVA: 0x0000B9EA File Offset: 0x00009BEA
		internal bool HasNoisemakerNotify { get; set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000179 RID: 377 RVA: 0x0000B9F3 File Offset: 0x00009BF3
		// (set) Token: 0x0600017A RID: 378 RVA: 0x0000B9FB File Offset: 0x00009BFB
		internal RoleTypes DeadDisplayRole { get; set; }
	}
}
