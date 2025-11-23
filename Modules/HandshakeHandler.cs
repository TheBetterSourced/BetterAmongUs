using System;
using System.Collections;
using System.Runtime.CompilerServices;
using BepInEx.Unity.IL2CPP.Utils;
using BetterAmongUs.Data;
using BetterAmongUs.Helpers;
using BetterAmongUs.Mono;
using Hazel;
using Il2CppInterop.Runtime.Attributes;

namespace BetterAmongUs.Modules
{
	// Token: 0x02000057 RID: 87
	
	
	internal class HandshakeHandler
	{
		// Token: 0x060001DC RID: 476 RVA: 0x0000F1C2 File Offset: 0x0000D3C2
		[HideFromIl2Cpp]
		internal HandshakeHandler(ExtendedPlayerInfo extendedData)
		{
			this.extendedData = extendedData;
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0000F1DE File Offset: 0x0000D3DE
		[HideFromIl2Cpp]
		private ExtendedPlayerInfo extendedData { get; }

		// Token: 0x060001DE RID: 478 RVA: 0x0000F1E6 File Offset: 0x0000D3E6
		internal void WaitSendSecretToPlayer()
		{
			MonoBehaviourExtensions.StartCoroutine(this.extendedData, this.CoWaitSendSecretToPlayer());
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000F1FB File Offset: 0x0000D3FB
		private IEnumerator CoWaitSendSecretToPlayer()
		{
			yield break;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000F20C File Offset: 0x0000D40C
		internal void ResendSecretToPlayer()
		{
			bool flag = !BAUPlugin.SendBetterRpc.Value;
			if (!flag)
			{
				bool flag2 = this.HasSendSharedSecret && this.extendedData.IsVerifiedBetterUser;
				if (!flag2)
				{
					this.HasSendSharedSecret = false;
					this.SendSecretToPlayer();
				}
			}
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000F25C File Offset: 0x0000D45C
		private void SendSecretToPlayer()
		{
			bool flag = this.extendedData._Data.Object.IsLocalPlayer();
			if (!flag)
			{
				bool hasSendSharedSecret = this.HasSendSharedSecret;
				if (!hasSendSharedSecret)
				{
					this.HasSendSharedSecret = true;
					MessageWriter messageWriter = AmongUsClient.Instance.StartRpcImmediately(this.extendedData._Data.NetId, (byte)151, (SendOption)1, this.extendedData._Data.ClientId);
					messageWriter.WriteBytes(this.SharedSecret.GetPublicKey());
					messageWriter.Write(this.SharedSecret.GetTempKey());
					AmongUsClient.Instance.FinishRpcImmediately(messageWriter);
				}
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000F2F8 File Offset: 0x0000D4F8
		internal void HandleSecretFromSender(MessageReader reader)
		{
			NetworkedPlayerInfo data = this.extendedData._Data;
			bool flag = data == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				PlayerControl @object = data.Object;
				flag2 = ((@object != null) ? new bool?(@object.IsLocalPlayer()) : null).GetValueOrDefault();
			}
			bool flag3 = flag2;
			if (!flag3)
			{
				byte[] otherPartyPublicKey = reader.ReadBytes();
				int tempKey = reader.ReadInt32();
				bool flag4 = this.SharedSecret.GenerateSharedSecret(otherPartyPublicKey).Length == 0;
				if (!flag4)
				{
					this.extendedData.IsBetterUser = true;
					this.TryHandlePendingVerificationData();
					this.SendSecretHashToSender(tempKey, this.extendedData._Data.ClientId);
					this.ResendSecretToPlayer();
				}
			}
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000F3C0 File Offset: 0x0000D5C0
		private void SendSecretHashToSender(int tempKey, int senderClientId)
		{
			bool flag = !BAUPlugin.SendBetterRpc.Value;
			if (!flag)
			{
				int sharedSecretHash = this.SharedSecret.GetSharedSecretHash();
				MessageWriter messageWriter = AmongUsClient.Instance.StartRpcImmediately(this.extendedData._Data.NetId, (byte)152, (SendOption)1, senderClientId);
				messageWriter.Write(tempKey);
				messageWriter.Write(sharedSecretHash);
				AmongUsClient.Instance.FinishRpcImmediately(messageWriter);
			}
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000F428 File Offset: 0x0000D628
		internal void HandleSecretHashFromPlayer(MessageReader reader)
		{
			int item = reader.ReadInt32();
			int item2 = reader.ReadInt32();
			this._pendingVerificationData = new ValueTuple<int, int>?(new ValueTuple<int, int>(item, item2));
			this.TryHandlePendingVerificationData();
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000F460 File Offset: 0x0000D660
		internal void TryHandlePendingVerificationData()
		{
			bool flag = this._pendingVerificationData == null;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				this._pendingVerificationData.GetValueOrDefault();
				flag2 = false;
			}
			bool flag3 = !flag2;
			if (flag3)
			{
				bool flag4 = this._pendingVerificationData == null;
				bool flag5;
				if (flag4)
				{
					flag5 = true;
				}
				else
				{
					this._pendingVerificationData.GetValueOrDefault();
					flag5 = false;
				}
				bool flag6 = !flag5;
				if (flag6)
				{
					bool flag7 = this.SharedSecret.GetSharedSecret().Length == 0;
					if (!flag7)
					{
						int? num = (this._pendingVerificationData != null) ? new int?(this._pendingVerificationData.GetValueOrDefault().Item1) : null;
						int? num2 = (this._pendingVerificationData != null) ? new int?(this._pendingVerificationData.GetValueOrDefault().Item2) : null;
						int? num3 = num;
						int num4 = this.SharedSecret.GetTempKey();
						bool flag8 = !(num3.GetValueOrDefault() == num4 & num3 != null);
						if (!flag8)
						{
							this.extendedData.IsBetterUser = true;
							num3 = num2;
							num4 = this.SharedSecret.GetSharedSecretHash();
							bool flag9 = num3.GetValueOrDefault() == num4 & num3 != null;
							if (flag9)
							{
								this.extendedData.IsVerifiedBetterUser = true;
							}
							this._pendingVerificationData = null;
						}
					}
				}
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x0000F5DA File Offset: 0x0000D7DA
		// (set) Token: 0x060001E7 RID: 487 RVA: 0x0000F5E2 File Offset: 0x0000D7E2
		private bool HasSendSharedSecret { get; set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000F5EB File Offset: 0x0000D7EB
		// (set) Token: 0x060001E9 RID: 489 RVA: 0x0000F5F3 File Offset: 0x0000D7F3
		internal SharedSecretExchange SharedSecret { get; set; } = new SharedSecretExchange();

		// Token: 0x040000F7 RID: 247
		
		private ValueTuple<int, int>? _pendingVerificationData;
	}
}
