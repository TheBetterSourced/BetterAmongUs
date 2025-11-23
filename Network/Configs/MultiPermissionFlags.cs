using System;

namespace BetterAmongUs.Network.Configs
{
	// Token: 0x02000045 RID: 69
	[Flags]
	internal enum MultiPermissionFlags : ushort
	{
		// Token: 0x0400008A RID: 138
		Contributor_1 = 1,
		// Token: 0x0400008B RID: 139
		Contributor_2 = 2,
		// Token: 0x0400008C RID: 140
		Contributor_3 = 4,
		// Token: 0x0400008D RID: 141
		Tester = 8,
		// Token: 0x0400008E RID: 142
		Staff = 16,
		// Token: 0x0400008F RID: 143
		Dev = 32,
		// Token: 0x04000090 RID: 144
		All = 64
	}
}
