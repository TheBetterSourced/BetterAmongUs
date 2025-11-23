using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using BetterAmongUs.Helpers;

namespace BetterAmongUs.Network.Configs
{
	// Token: 0x02000044 RID: 68
	
	
	internal class BannedUserData
	{
		// Token: 0x060000EC RID: 236 RVA: 0x0000A4A9 File Offset: 0x000086A9
		[JsonConstructor]
		public BannedUserData(string name = "", string puid = "", string friendCode = "", string reason = "")
		{
			this.Name = name;
			this.Puid = puid;
			this.FriendCode = friendCode;
			this.Reason = reason;
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000ED RID: 237 RVA: 0x0000A4D0 File Offset: 0x000086D0
		// (set) Token: 0x060000EE RID: 238 RVA: 0x0000A4D8 File Offset: 0x000086D8
		internal bool IsLocalBan { get; private set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000EF RID: 239 RVA: 0x0000A4E1 File Offset: 0x000086E1
		[JsonPropertyName("name")]
		internal string Name { get; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x0000A4E9 File Offset: 0x000086E9
		[JsonPropertyName("puid")]
		internal string Puid { get; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x0000A4F1 File Offset: 0x000086F1
		[JsonPropertyName("friendcode")]
		internal string FriendCode { get; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x0000A4F9 File Offset: 0x000086F9
		[JsonPropertyName("reason")]
		internal string Reason { get; }

		// Token: 0x060000F3 RID: 243 RVA: 0x0000A504 File Offset: 0x00008704
		internal static bool CheckLocalBan(out BannedUserData bannedData)
		{
			bannedData = null;
			bool isBanned = BannedUserData.IsBanned;
			bool result;
			if (isBanned)
			{
				result = true;
			}
			else
			{
				bool flag = DestroyableSingleton<EOSManager>.Instance;
				if (flag)
				{
					List<BannedUserData> allBannedUsers = BannedUserData.AllBannedUsers;
					bool flag2 = allBannedUsers == null;
					BannedUserData bannedUserData;
					if (flag2)
					{
						bannedUserData = null;
					}
					else
					{
						bannedUserData = allBannedUsers.FirstOrDefault((BannedUserData user) => user.Puid == DestroyableSingleton<EOSManager>.Instance.ProductUserId.GetHashStr() || user.FriendCode == DestroyableSingleton<EOSManager>.Instance.FriendCode.GetHashStr());
					}
					BannedUserData bannedUserData2 = bannedUserData;
					bool flag3 = bannedUserData2 != null;
					if (flag3)
					{
						bannedData = bannedUserData2;
						bannedUserData2.IsLocalBan = true;
						BannedUserData.IsBanned = true;
						return true;
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0000A5A0 File Offset: 0x000087A0
		internal static bool CheckPlayerBan(NetworkedPlayerInfo data)
		{
			List<BannedUserData> allBannedUsers = BannedUserData.AllBannedUsers;
			return ((allBannedUsers != null) ? allBannedUsers.FirstOrDefault((BannedUserData user) => user.Puid == data.GetHashPuid() || user.FriendCode == data.GetHashFriendcode()) : null) != null;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0000A5E0 File Offset: 0x000087E0
		internal static bool CheckPuidBan(string puid)
		{
			List<BannedUserData> allBannedUsers = BannedUserData.AllBannedUsers;
			return ((allBannedUsers != null) ? allBannedUsers.FirstOrDefault((BannedUserData user) => user.Puid == puid.GetHashStr()) : null) != null;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000A620 File Offset: 0x00008820
		internal static bool CheckFriendCodeBan(string friendcode)
		{
			List<BannedUserData> allBannedUsers = BannedUserData.AllBannedUsers;
			return ((allBannedUsers != null) ? allBannedUsers.FirstOrDefault((BannedUserData user) => user.FriendCode == friendcode.GetHashStr()) : null) != null;
		}

		// Token: 0x04000087 RID: 135
		internal static List<BannedUserData> AllBannedUsers = new List<BannedUserData>(1)
		{
			new BannedUserData("Default", "", "", "")
		};

		// Token: 0x04000088 RID: 136
		internal static bool IsBanned = false;
	}
}
