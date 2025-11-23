using System;
using System.Linq;
using System.Runtime.CompilerServices;
using BetterAmongUs.Helpers;
using BetterAmongUs.Managers;
using BetterAmongUs.Modules;
using BetterAmongUs.Network.Configs;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;

namespace BetterAmongUs.Mono
{
	// Token: 0x0200004C RID: 76
	
	
	internal class ExtendedPlayerInfo : MonoBehaviour, IMonoExtension<NetworkedPlayerInfo>, IMonoExtension
	{
		// Token: 0x0600015B RID: 347 RVA: 0x0000B6B0 File Offset: 0x000098B0
		internal ExtendedPlayerInfo()
		{
			this.HandshakeHandler = new HandshakeHandler(this);
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600015C RID: 348 RVA: 0x0000B70D File Offset: 0x0000990D
		// (set) Token: 0x0600015D RID: 349 RVA: 0x0000B715 File Offset: 0x00009915
		public NetworkedPlayerInfo BaseMono { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600015E RID: 350 RVA: 0x0000B720 File Offset: 0x00009920
		internal NetworkedPlayerInfo _Data
		{
			get
			{
				return this.BaseMono;
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000B738 File Offset: 0x00009938
		[HideFromIl2Cpp]
		internal void SetInfo(NetworkedPlayerInfo data)
		{
			bool flag = this.hasSet;
			if (!flag)
			{
				this.MyUserData = UserData.GetPlayerUserData(data);
				this._PlayerId = data.PlayerId;
				this.hasSet = true;
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000B774 File Offset: 0x00009974
		private void Awake()
		{
			bool flag = !this.RegisterExtension();
			if (!flag)
			{
				this.HandshakeHandler.WaitSendSecretToPlayer();
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000B79E File Offset: 0x0000999E
		private void OnDestroy()
		{
			this.UnregisterExtension();
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000B7A8 File Offset: 0x000099A8
		internal void Update()
		{
			float deltaTime = Time.deltaTime;
			this.AntiCheatInfo.TimeSinceLastTask += deltaTime;
			bool flag = this.AntiCheatInfo.RPCSentPS > 0;
			if (flag)
			{
				bool flag2 = this._Data.IsCheater();
				bool flag3 = this.AntiCheatInfo.RPCSentPS >= 50 && !flag2;
				if (flag3)
				{
					BetterNotificationManager.NotifyCheat(this._Data.Object, Translator.GetString("AntiCheat.Reason.RPCSentPS", null, false, true, false), Translator.GetString("AntiCheat.UnauthorizedAction", null, false, true, false), true, false);
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
					defaultInterpolatedStringHandler.AppendFormatted(this._Data.Object.BetterData().RealName);
					defaultInterpolatedStringHandler.AppendLiteral(" ");
					defaultInterpolatedStringHandler.AppendFormatted<int>(this.AntiCheatInfo.RPCSentPS);
					defaultInterpolatedStringHandler.AppendLiteral(" Sent.");
					Logger.LogCheat(defaultInterpolatedStringHandler.ToStringAndClear(), "AntiCheat", false, true);
				}
				this.timeAccumulator += deltaTime;
				bool flag4 = (double)this.timeAccumulator >= 0.25 - 0.005 * (double)this.AntiCheatInfo.RPCSentPS;
				if (flag4)
				{
					ExtendedAntiCheatInfo antiCheatInfo = this.AntiCheatInfo;
					int rpcsentPS = antiCheatInfo.RPCSentPS;
					antiCheatInfo.RPCSentPS = rpcsentPS - 1;
					this.timeAccumulator = 0f;
				}
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000163 RID: 355 RVA: 0x0000B90D File Offset: 0x00009B0D
		[HideFromIl2Cpp]
		internal HandshakeHandler HandshakeHandler { get; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000164 RID: 356 RVA: 0x0000B915 File Offset: 0x00009B15
		// (set) Token: 0x06000165 RID: 357 RVA: 0x0000B91D File Offset: 0x00009B1D
		[HideFromIl2Cpp]
		internal UserData MyUserData { get; private set; } = UserData.AllUsers.First<UserData>();

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000166 RID: 358 RVA: 0x0000B926 File Offset: 0x00009B26
		// (set) Token: 0x06000167 RID: 359 RVA: 0x0000B92E File Offset: 0x00009B2E
		internal byte _PlayerId { get; private set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000168 RID: 360 RVA: 0x0000B938 File Offset: 0x00009B38
		internal string RealName
		{
			get
			{
				NetworkedPlayerInfo data = this._Data;
				return ((data != null) ? data.PlayerName : null) ?? "???";
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000169 RID: 361 RVA: 0x0000B96C File Offset: 0x00009B6C
		// (set) Token: 0x0600016A RID: 362 RVA: 0x0000B974 File Offset: 0x00009B74
		internal string NameSetAsLast { get; set; } = string.Empty;

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600016B RID: 363 RVA: 0x0000B97D File Offset: 0x00009B7D
		// (set) Token: 0x0600016C RID: 364 RVA: 0x0000B985 File Offset: 0x00009B85
		internal bool IsBetterUser { get; set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600016D RID: 365 RVA: 0x0000B98E File Offset: 0x00009B8E
		// (set) Token: 0x0600016E RID: 366 RVA: 0x0000B996 File Offset: 0x00009B96
		internal bool IsVerifiedBetterUser { get; set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600016F RID: 367 RVA: 0x0000B99F File Offset: 0x00009B9F
		// (set) Token: 0x06000170 RID: 368 RVA: 0x0000B9A7 File Offset: 0x00009BA7
		internal bool HasShowDcMsg { get; set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000171 RID: 369 RVA: 0x0000B9B0 File Offset: 0x00009BB0
		// (set) Token: 0x06000172 RID: 370 RVA: 0x0000B9B8 File Offset: 0x00009BB8
		internal DisconnectReasons DisconnectReason { get; set; } = (DisconnectReasons)255;

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000173 RID: 371 RVA: 0x0000B9C1 File Offset: 0x00009BC1
		[HideFromIl2Cpp]
		internal ExtendedRoleInfo RoleInfo { get; } = new ExtendedRoleInfo();

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000174 RID: 372 RVA: 0x0000B9C9 File Offset: 0x00009BC9
		[HideFromIl2Cpp]
		internal ExtendedAntiCheatInfo AntiCheatInfo { get; } = new ExtendedAntiCheatInfo();

		// Token: 0x040000C2 RID: 194
		private bool hasSet;

		// Token: 0x040000C3 RID: 195
		private float timeAccumulator;
	}
}
