using System;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using BetterAmongUs.Helpers;

namespace BetterAmongUs.Items.Structs
{
	// Token: 0x020000AC RID: 172
	
	
	internal class UserInfo
	{
		// Token: 0x0600032C RID: 812 RVA: 0x00015CB4 File Offset: 0x00013EB4
		[JsonConstructor]
		public UserInfo(string playerName, string hashPuid, string friendCode, string reason)
		{
			this.PlayerName = playerName;
			this.HashPuid = hashPuid;
			this.FriendCode = friendCode;
			this.Reason = reason;
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00015CE0 File Offset: 0x00013EE0
		internal bool CheckPlayerData(NetworkedPlayerInfo data)
		{
			return this.CheckPlayerDataWithReason(data).check;
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00015D00 File Offset: 0x00013F00
		internal (bool check, string reason) CheckPlayerDataWithReason(NetworkedPlayerInfo data)
		{
			bool flag = (!string.IsNullOrEmpty(data.GetHashPuid()) && this.HashPuid == data.GetHashPuid()) || (!string.IsNullOrEmpty(data.FriendCode) && this.FriendCode == data.FriendCode);
			ValueTuple<bool, string> result;
			if (flag)
			{
				result = new ValueTuple<bool, string>(true, this.Reason);
			}
			else
			{
				bool flag2 = !string.IsNullOrEmpty(data.PlayerName) && this.PlayerName == data.PlayerName;
				if (flag2)
				{
					result = new ValueTuple<bool, string>(true, this.Reason);
				}
				else
				{
					result = new ValueTuple<bool, string>(false, "");
				}
			}
			return result;
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600032F RID: 815 RVA: 0x00015DAA File Offset: 0x00013FAA
		// (set) Token: 0x06000330 RID: 816 RVA: 0x00015DB2 File Offset: 0x00013FB2
		[JsonPropertyName("playerName")]
		public string PlayerName { get; set; }

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000331 RID: 817 RVA: 0x00015DBB File Offset: 0x00013FBB
		// (set) Token: 0x06000332 RID: 818 RVA: 0x00015DC3 File Offset: 0x00013FC3
		[JsonPropertyName("hashPuid")]
		public string HashPuid { get; set; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000333 RID: 819 RVA: 0x00015DCC File Offset: 0x00013FCC
		// (set) Token: 0x06000334 RID: 820 RVA: 0x00015DD4 File Offset: 0x00013FD4
		[JsonPropertyName("friendCode")]
		public string FriendCode { get; set; }

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000335 RID: 821 RVA: 0x00015DDD File Offset: 0x00013FDD
		// (set) Token: 0x06000336 RID: 822 RVA: 0x00015DE5 File Offset: 0x00013FE5
		[JsonPropertyName("reason")]
		public string Reason { get; set; }
	}
}
