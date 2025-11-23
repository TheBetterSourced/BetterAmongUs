using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AmongUs.GameOptions;

namespace BetterAmongUs.Helpers
{
	// Token: 0x020000CA RID: 202
	
	
	internal static class RoleHelper
	{
		// Token: 0x06000492 RID: 1170 RVA: 0x0001C018 File Offset: 0x0001A218
		internal static RoleBehaviour GetBehaviour(this RoleTypes role)
		{
			RoleBehaviour roleBehaviour;
			bool flag = !RoleHelper.roleLookup.Value.TryGetValue(role, out roleBehaviour);
			RoleBehaviour result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = roleBehaviour;
			}
			return result;
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0001C04C File Offset: 0x0001A24C
		internal static bool IsImpostorRole(RoleTypes role)
		{
			return role.GetBehaviour().TeamType == (RoleTeamTypes)1;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0001C06C File Offset: 0x0001A26C
		internal static string GetRoleName(this RoleTypes role)
		{
			bool flag = role == (RoleTypes)7;
			string result;
			if (flag)
			{
				RoleBehaviour behaviour = ((RoleTypes)1).GetBehaviour();
				result = (((behaviour != null) ? behaviour.NiceName : null) ?? "???");
			}
			else
			{
				bool flag2 = role == (RoleTypes)6;
				if (flag2)
				{
					RoleBehaviour behaviour2 = ((RoleTypes)0).GetBehaviour();
					result = (((behaviour2 != null) ? behaviour2.NiceName : null) ?? "???");
				}
				else
				{
					RoleBehaviour behaviour3 = role.GetBehaviour();
					result = (((behaviour3 != null) ? behaviour3.NiceName : null) ?? "???");
				}
			}
			return result;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0001C104 File Offset: 0x0001A304
		internal static string GetRoleHex(this RoleTypes role)
		{
			string text;
			bool flag = RoleHelper.RoleColor.TryGetValue(role, out text);
			string result;
			if (flag)
			{
				result = text;
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x0001C134 File Offset: 0x0001A334
		internal static Dictionary<RoleTypes, string> RoleColor
		{
			get
			{
				return new Dictionary<RoleTypes, string>
				{
					{
						(RoleTypes)6,
						"#8cffff"
					},
					{
						(RoleTypes)4,
						"#8cffff"
					},
					{
						(RoleTypes)0,
						"#8cffff"
					},
					{
						(RoleTypes)2,
						"#00d9d9"
					},
					{
						(RoleTypes)3,
						"#8f8f8f"
					},
					{
						(RoleTypes)8,
						"#fc7c7c"
					},
					{
						(RoleTypes)10,
						"#59f002"
					},
					{
						(RoleTypes)12,
						"#0027FF"
					},
					{
						(RoleTypes)7,
						"#f00202"
					},
					{
						(RoleTypes)1,
						"#f00202"
					},
					{
						(RoleTypes)5,
						"#f06102"
					},
					{
						(RoleTypes)9,
						"#d100b9"
					},
					{
						(RoleTypes)18,
						"#367400"
					}
				};
			}
		}

		// Token: 0x04000161 RID: 353
		private static readonly Lazy<Dictionary<RoleTypes, RoleBehaviour>> roleLookup = new Lazy<Dictionary<RoleTypes, RoleBehaviour>>(delegate()
		{
			Dictionary<RoleTypes, RoleBehaviour> dictionary = new Dictionary<RoleTypes, RoleBehaviour>();
			foreach (RoleBehaviour roleBehaviour in DestroyableSingleton<RoleManager>.Instance.AllRoles)
			{
				dictionary[roleBehaviour.Role] = roleBehaviour;
			}
			return dictionary;
		});
	}
}
