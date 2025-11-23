using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using BetterAmongUs.Helpers;

namespace BetterAmongUs.Network.Configs
{
	// Token: 0x02000048 RID: 72
	
	
	internal class UserData
	{
		// Token: 0x0600011A RID: 282 RVA: 0x0000AB7C File Offset: 0x00008D7C
		[JsonConstructor]
		public UserData(string name = "", string puid = "", string friendCode = "", string overheadTag = "", string overheadColor = "", ushort permissions = 0)
		{
			this.Name = name;
			this.Puid = puid;
			this.FriendCode = friendCode;
			this.OverheadTag = overheadTag;
			this.OverheadColor = overheadColor;
			this.Permissions = permissions;
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600011B RID: 283 RVA: 0x0000ABB9 File Offset: 0x00008DB9
		// (set) Token: 0x0600011C RID: 284 RVA: 0x0000ABC1 File Offset: 0x00008DC1
		internal bool IsLocalData { get; private set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600011D RID: 285 RVA: 0x0000ABCA File Offset: 0x00008DCA
		// (set) Token: 0x0600011E RID: 286 RVA: 0x0000ABD2 File Offset: 0x00008DD2
		[JsonPropertyName("name")]
		internal string Name { get; private set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600011F RID: 287 RVA: 0x0000ABDB File Offset: 0x00008DDB
		// (set) Token: 0x06000120 RID: 288 RVA: 0x0000ABE3 File Offset: 0x00008DE3
		[JsonPropertyName("puid")]
		internal string Puid { get; private set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000121 RID: 289 RVA: 0x0000ABEC File Offset: 0x00008DEC
		// (set) Token: 0x06000122 RID: 290 RVA: 0x0000ABF4 File Offset: 0x00008DF4
		[JsonPropertyName("friendcode")]
		internal string FriendCode { get; private set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000123 RID: 291 RVA: 0x0000ABFD File Offset: 0x00008DFD
		// (set) Token: 0x06000124 RID: 292 RVA: 0x0000AC05 File Offset: 0x00008E05
		[JsonPropertyName("overheadtag")]
		internal string OverheadTag { get; private set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000125 RID: 293 RVA: 0x0000AC0E File Offset: 0x00008E0E
		// (set) Token: 0x06000126 RID: 294 RVA: 0x0000AC16 File Offset: 0x00008E16
		[JsonPropertyName("overheadColor")]
		internal string OverheadColor { get; private set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000127 RID: 295 RVA: 0x0000AC1F File Offset: 0x00008E1F
		// (set) Token: 0x06000128 RID: 296 RVA: 0x0000AC27 File Offset: 0x00008E27
		[JsonPropertyName("permissions")]
		internal ushort Permissions { get; private set; }

		// Token: 0x06000129 RID: 297 RVA: 0x0000AC30 File Offset: 0x00008E30
		internal static void TrySetLocalData()
		{
			bool flag = !UserData.HasLocalData && DestroyableSingleton<EOSManager>.Instance;
			if (flag)
			{
				List<UserData> allUsers = UserData.AllUsers;
				bool flag2 = allUsers == null;
				UserData userData;
				if (flag2)
				{
					userData = null;
				}
				else
				{
					userData = allUsers.FirstOrDefault((UserData user) => user.Puid == DestroyableSingleton<EOSManager>.Instance.ProductUserId.GetHashStr() || user.FriendCode == DestroyableSingleton<EOSManager>.Instance.FriendCode.GetHashStr());
				}
				UserData userData2 = userData;
				bool flag3 = userData2 != null;
				if (flag3)
				{
					Logger.Log("Found local UserData(" + userData2.Name + ")", "Log", true, System.ConsoleColor.White, false);
					userData2.IsLocalData = true;
					BAUPlugin.MyData = new UserData(userData2.Name, userData2.Puid, userData2.FriendCode, userData2.OverheadTag, userData2.OverheadColor, userData2.Permissions)
					{
						IsLocalData = true
					};
					UserData.HasLocalData = true;
				}
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000AD10 File Offset: 0x00008F10
		internal static UserData GetPlayerUserData(NetworkedPlayerInfo data)
		{
			List<UserData> allUsers = UserData.AllUsers;
			return ((allUsers != null) ? allUsers.FirstOrDefault((UserData user) => user.Puid == data.GetHashPuid() || user.FriendCode == data.GetHashFriendcode()) : null) ?? UserData.AllUsers.First<UserData>();
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000AD5C File Offset: 0x00008F5C
		internal static UserData GetPlayerUserDataFromPuid(string puid)
		{
			List<UserData> allUsers = UserData.AllUsers;
			return ((allUsers != null) ? allUsers.FirstOrDefault((UserData user) => user.Puid == puid.GetHashStr()) : null) ?? UserData.AllUsers.First<UserData>();
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000ADA8 File Offset: 0x00008FA8
		internal static UserData GetPlayerUserDataFromFriendCode(string friendcode)
		{
			List<UserData> allUsers = UserData.AllUsers;
			return ((allUsers != null) ? allUsers.FirstOrDefault((UserData user) => user.FriendCode == friendcode.GetHashStr()) : null) ?? UserData.AllUsers.First<UserData>();
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000ADF4 File Offset: 0x00008FF4
		private bool HasPermission(MultiPermissionFlags permissionFlags)
		{
			return (this.Permissions & 64) == 64 || (this.Permissions & (ushort)permissionFlags) == (ushort)permissionFlags;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000AE24 File Offset: 0x00009024
		internal bool IsDev()
		{
			return this.HasPermission(MultiPermissionFlags.Dev);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000AE40 File Offset: 0x00009040
		internal bool IsTester()
		{
			return this.HasPermission(MultiPermissionFlags.Tester);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0000AE5C File Offset: 0x0000905C
		internal bool IsSponsorTier3()
		{
			return this.HasPermission(MultiPermissionFlags.Contributor_3);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000AE78 File Offset: 0x00009078
		internal bool IsSponsorTier2()
		{
			return this.HasPermission(MultiPermissionFlags.Contributor_2 | MultiPermissionFlags.Contributor_3);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000AE94 File Offset: 0x00009094
		internal bool IsSponsorTier1()
		{
			return this.IsSponsor();
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000AEAC File Offset: 0x000090AC
		internal bool IsSponsor()
		{
			return this.HasPermission(MultiPermissionFlags.Contributor_1 | MultiPermissionFlags.Contributor_2 | MultiPermissionFlags.Contributor_3 | MultiPermissionFlags.Dev);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000AEC8 File Offset: 0x000090C8
		internal bool HasAll()
		{
			return (this.Permissions & 64) == 64;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000AEE8 File Offset: 0x000090E8
		internal bool IsVerified()
		{
			return this.Puid == DestroyableSingleton<EOSManager>.Instance.ProductUserId.GetHashStr() && this.FriendCode == DestroyableSingleton<EOSManager>.Instance.FriendCode.GetHashStr();
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000AF34 File Offset: 0x00009134
		internal bool IsVerified(NetworkedPlayerInfo data)
		{
			return this.Puid == (((data != null) ? data.Puid : null) ?? string.Empty).GetHashStr() && this.FriendCode == (((data != null) ? data.FriendCode : null) ?? string.Empty).GetHashStr();
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000AFA4 File Offset: 0x000091A4
		internal bool IsVerified(PlayerControl player)
		{
			string puid = this.Puid;
			bool flag = player == null;
			string text;
			if (flag)
			{
				text = null;
			}
			else
			{
				NetworkedPlayerInfo data = player.Data;
				text = ((data != null) ? data.Puid : null);
			}
			bool flag2 = puid == (text ?? string.Empty).GetHashStr();
			bool result;
			if (flag2)
			{
				string friendCode = this.FriendCode;
				bool flag3 = player == null;
				string text2;
				if (flag3)
				{
					text2 = null;
				}
				else
				{
					NetworkedPlayerInfo data2 = player.Data;
					text2 = ((data2 != null) ? data2.FriendCode : null);
				}
				result = (friendCode == (text2 ?? string.Empty).GetHashStr());
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x040000A6 RID: 166
		internal static List<UserData> AllUsers = new List<UserData>(1)
		{
			new UserData("Default", "", "", "", "", 0)
		};

		// Token: 0x040000A7 RID: 167
		private static bool HasLocalData = false;
	}
}
