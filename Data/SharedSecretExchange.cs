using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace BetterAmongUs.Data
{
	// Token: 0x020000CE RID: 206
	
	
	internal class SharedSecretExchange
	{
		// Token: 0x060004C4 RID: 1220 RVA: 0x0001D904 File Offset: 0x0001BB04
		internal SharedSecretExchange()
		{
			this.dh = ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256);
			this.publicKey = this.dh.ExportSubjectPublicKeyInfo();
			Random random = new Random();
			this.tempKey = random.Next();
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0001D958 File Offset: 0x0001BB58
		internal byte[] GetPublicKey()
		{
			return this.publicKey;
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0001D970 File Offset: 0x0001BB70
		internal int GetTempKey()
		{
			return this.tempKey;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0001D988 File Offset: 0x0001BB88
		internal byte[] GetSharedSecret()
		{
			return this.sharedSecret;
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0001D9A0 File Offset: 0x0001BBA0
		internal byte[] GenerateSharedSecret(byte[] otherPartyPublicKey)
		{
			bool flag = this.sharedSecret.Length != 0;
			byte[] result;
			if (flag)
			{
				result = this.sharedSecret;
			}
			else
			{
				byte[] array;
				try
				{
					using (ECDiffieHellman ecdiffieHellman = ECDiffieHellman.Create())
					{
						int num;
						ecdiffieHellman.ImportSubjectPublicKeyInfo(otherPartyPublicKey, out num);
						this.sharedSecret = this.dh.DeriveKeyMaterial(ecdiffieHellman.PublicKey);
						this.dh.Dispose();
						array = this.sharedSecret;
					}
				}
				catch (System.Exception ex)
				{
					Logger.Error("Error generating shared secret: " + ex.Message, "Error", false, true);
					array = Array.Empty<byte>();
				}
				result = array;
			}
			return result;
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0001DA68 File Offset: 0x0001BC68
		internal int GetSharedSecretHash()
		{
			bool flag = this.sharedSecret.Length == 0;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				int num;
				using (SHA256 sha = SHA256.Create())
				{
					num = Math.Abs(BitConverter.ToInt32(sha.ComputeHash(this.sharedSecret), 0));
				}
				result = num;
			}
			return result;
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x0001DACC File Offset: 0x0001BCCC
		// (set) Token: 0x060004CB RID: 1227 RVA: 0x0001DAD4 File Offset: 0x0001BCD4
		internal bool HasBeenCleared { get; private set; }

		// Token: 0x060004CC RID: 1228 RVA: 0x0001DAE0 File Offset: 0x0001BCE0
		internal void ClearData()
		{
			bool hasBeenCleared = this.HasBeenCleared;
			if (!hasBeenCleared)
			{
				this.HasBeenCleared = true;
				this.publicKey = Array.Empty<byte>();
				this.tempKey = 0;
				this.sharedSecret = Array.Empty<byte>();
			}
		}

		// Token: 0x04000171 RID: 369
		private readonly ECDiffieHellman dh;

		// Token: 0x04000172 RID: 370
		private byte[] publicKey;

		// Token: 0x04000173 RID: 371
		private int tempKey;

		// Token: 0x04000174 RID: 372
		private byte[] sharedSecret = Array.Empty<byte>();
	}
}
