using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace BetterAmongUs.Helpers
{
	// Token: 0x020000C3 RID: 195
	internal class GamePrefabHelper
	{
		// Token: 0x06000436 RID: 1078 RVA: 0x00019F28 File Offset: 0x00018128
		
		internal static UnityEngine.Object GetPrefabByName(string objectName)
		{
			UnityEngine.Object @object = Resources.FindObjectsOfTypeAll(Il2CppType.Of<UnityEngine.Object>()).FirstOrDefault(delegate(UnityEngine.Object obj)
			{
				HideFlags hideFlags = obj.hideFlags;
				return false;
			});
			bool flag = @object != null;
			UnityEngine.Object result;
			if (flag)
			{
				result = @object;
			}
			else
			{
				result = null;
			}
			return result;
		}
	}
}
