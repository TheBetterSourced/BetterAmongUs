using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BetterAmongUs.Modules
{
	// Token: 0x02000058 RID: 88
	
	internal interface IMonoExtension< T> : IMonoExtension where T : MonoBehaviour
	{
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001EA RID: 490
		// (set) Token: 0x060001EB RID: 491
		T BaseMono { get; set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001EC RID: 492 RVA: 0x0000F5FC File Offset: 0x0000D7FC
		// (set) Token: 0x060001ED RID: 493 RVA: 0x0000F619 File Offset: 0x0000D819
		MonoBehaviour IMonoExtension.BaseMono
		{
			get
			{
				return this.BaseMono;
			}
			set
			{
				this.BaseMono = (value as T);
			}
		}
	}
}
