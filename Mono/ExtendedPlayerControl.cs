using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BepInEx.Unity.IL2CPP.Utils;
using BetterAmongUs.Modules;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;

namespace BetterAmongUs.Mono
{
	// Token: 0x0200004B RID: 75
	
	
	internal class ExtendedPlayerControl : MonoBehaviour, IMonoExtension<PlayerControl>, IMonoExtension
	{
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000153 RID: 339 RVA: 0x0000B5DD File Offset: 0x000097DD
		// (set) Token: 0x06000154 RID: 340 RVA: 0x0000B5E5 File Offset: 0x000097E5
		public PlayerControl BaseMono { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000155 RID: 341 RVA: 0x0000B5F0 File Offset: 0x000097F0
		internal PlayerControl _Player
		{
			get
			{
				return this.BaseMono;
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000B608 File Offset: 0x00009808
		private void Awake()
		{
			bool flag = !this.RegisterExtension();
			if (!flag)
			{
				MonoBehaviourExtensions.StartCoroutine(this, this.CoAddBetterData());
				this._Player.gameObject.AddComponent<PlayerInfoDisplay>().Init(this._Player);
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000B64F File Offset: 0x0000984F
		[HideFromIl2Cpp]
		private IEnumerator CoAddBetterData()
		{
			yield break;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000B660 File Offset: 0x00009860
		internal static void TryCreateExtendedData(NetworkedPlayerInfo data)
		{
			bool flag = data.BetterData() == null;
			if (flag)
			{
				data.gameObject.AddComponent<ExtendedPlayerInfo>().SetInfo(data);
			}
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000B692 File Offset: 0x00009892
		private void OnDestroy()
		{
			this.UnregisterExtension();
		}

		// Token: 0x040000B6 RID: 182
		internal readonly Dictionary<NetworkedPlayerInfo, string> NameSetLastFor = new Dictionary<NetworkedPlayerInfo, string>();
	}
}
