using System;
using System.Runtime.CompilerServices;

namespace BetterAmongUs.Helpers
{
	// Token: 0x020000C0 RID: 192
	
	
	internal static class CastHelper
	{
		// Token: 0x06000428 RID: 1064 RVA: 0x00019A44 File Offset: 0x00017C44
		internal static bool TryCast< T>(this object obj)
		{
			return obj is T;
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00019A60 File Offset: 0x00017C60
		internal static bool TryCast<T>(this object obj, out T item) where T : class
		{
			bool flag = obj != null;
			if (flag)
			{
				T t = obj as T;
				bool flag2 = t != null;
				if (flag2)
				{
					item = t;
					return true;
				}
			}
			item = default(T);
			return false;
		}
	}
}
