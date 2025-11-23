using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;

namespace BetterAmongUs.Helpers
{
	// Token: 0x020000C5 RID: 197
	
	
	internal static class Il2CppExtensions
	{
		// Token: 0x0600043D RID: 1085 RVA: 0x0001A180 File Offset: 0x00018380
		internal static void ForEachIl2Cpp< T>(this Il2CppSystem.Collections.Generic.IEnumerable<T> source, Action<T> action)
		{
			bool flag = source == null || action == null;
			if (!flag)
			{
				Il2CppSystem.Collections.Generic.List<T> list = new Il2CppSystem.Collections.Generic.List<T>(source);
				for (int i = 0; i < list.Count; i++)
				{
					action(list[i]);
				}
			}
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0001A1CC File Offset: 0x000183CC
		internal static T FirstOrDefaultIl2Cpp< T>(this Il2CppSystem.Collections.Generic.IEnumerable<T> source, Func<T, bool> predicate)
		{
			bool flag = source == null || predicate == null;
			T result;
			if (flag)
			{
				result = default(T);
			}
			else
			{
				Il2CppSystem.Collections.Generic.List<T> list = new Il2CppSystem.Collections.Generic.List<T>(source);
				for (int i = 0; i < list.Count; i++)
				{
					T t = list[i];
					bool flag2 = t != null && predicate(t);
					if (flag2)
					{
						return t;
					}
				}
				result = default(T);
			}
			return result;
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x0001A250 File Offset: 0x00018450
		internal static void ForEachIl2Cpp< T>(this Il2CppSystem.Collections.Generic.List<T> source, Action<T> action)
		{
			bool flag = source == null || action == null;
			if (!flag)
			{
				for (int i = 0; i < source.Count; i++)
				{
					action(source[i]);
				}
			}
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0001A294 File Offset: 0x00018494
		internal static T FirstOrDefaultIl2Cpp< T>(this Il2CppSystem.Collections.Generic.List<T> source, Func<T, bool> predicate)
		{
			bool flag = source == null || predicate == null;
			T result;
			if (flag)
			{
				result = default(T);
			}
			else
			{
				for (int i = 0; i < source.Count; i++)
				{
					T t = source[i];
					bool flag2 = t != null && predicate(t);
					if (flag2)
					{
						return t;
					}
				}
				result = default(T);
			}
			return result;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0001A30C File Offset: 0x0001850C
		public static bool AnyIl2Cpp< T>(this Il2CppSystem.Collections.Generic.List<T> list, Func<T, bool> predicate)
		{
			for (int i = 0; i < list.Count; i++)
			{
				bool flag = predicate(list[i]);
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0001A34C File Offset: 0x0001854C
		internal static int CountIl2Cpp< T>(this Il2CppSystem.Collections.Generic.List<T> source, Func<T, bool> predicate = null)
		{
			bool flag = source == null;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				int num = 0;
				for (int i = 0; i < source.Count; i++)
				{
					bool flag2 = predicate == null || predicate(source[i]);
					if (flag2)
					{
						num++;
					}
				}
				result = num;
			}
			return result;
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0001A3A8 File Offset: 0x000185A8
		internal static Il2CppSystem.Collections.Generic.List<T> WhereIl2Cpp< T>(this Il2CppSystem.Collections.Generic.List<T> source, Func<T, bool> predicate)
		{
			bool flag = source == null || predicate == null;
			Il2CppSystem.Collections.Generic.List<T> result;
			if (flag)
			{
				result = new Il2CppSystem.Collections.Generic.List<T>();
			}
			else
			{
				Il2CppSystem.Collections.Generic.List<T> list = new Il2CppSystem.Collections.Generic.List<T>();
				for (int i = 0; i < source.Count; i++)
				{
					T t = source[i];
					bool flag2 = predicate(t);
					if (flag2)
					{
						list.Add(t);
					}
				}
				result = list;
			}
			return result;
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0001A414 File Offset: 0x00018614
		internal static bool AllIl2Cpp< T>(this Il2CppSystem.Collections.Generic.List<T> source, Func<T, bool> predicate)
		{
			bool flag = source == null || predicate == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				for (int i = 0; i < source.Count; i++)
				{
					bool flag2 = !predicate(source[i]);
					if (flag2)
					{
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0001A46C File Offset: 0x0001866C
		internal static bool ContainsIl2Cpp< T>(this Il2CppSystem.Collections.Generic.List<T> source, T value) where T : Il2CppObjectBase
		{
			bool flag = source == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				for (int i = 0; i < source.Count; i++)
				{
					T t = source[i];
					bool flag2 = t != null && t.Equals(value);
					if (flag2)
					{
						return true;
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0001A4D4 File Offset: 0x000186D4
		internal static Il2CppSystem.Collections.Generic.List<TResult> SelectIl2Cpp< T,  TResult>(this Il2CppSystem.Collections.Generic.List<T> source, Func<T, TResult> selector)
		{
			bool flag = source == null || selector == null;
			Il2CppSystem.Collections.Generic.List<TResult> result;
			if (flag)
			{
				result = new Il2CppSystem.Collections.Generic.List<TResult>();
			}
			else
			{
				Il2CppSystem.Collections.Generic.List<TResult> list = new Il2CppSystem.Collections.Generic.List<TResult>();
				for (int i = 0; i < source.Count; i++)
				{
					list.Add(selector(source[i]));
				}
				result = list;
			}
			return result;
		}
	}
}
