using System;
using System.Collections;
using System.Runtime.CompilerServices;
using BetterAmongUs.Network.Configs;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;

namespace BetterAmongUs.Network.Loaders
{
	// Token: 0x02000043 RID: 67
	
	
	internal class UpdateLoader : MonoBehaviour
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x0000A482 File Offset: 0x00008682
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x0000A489 File Offset: 0x00008689
		internal static UpdateData UpdateInfo { get; private set; }

		// Token: 0x060000EA RID: 234 RVA: 0x0000A491 File Offset: 0x00008691
		[HideFromIl2Cpp]
		internal IEnumerator CoFetchUpdateData()
		{
			yield break;
		}
	}
}
