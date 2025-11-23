using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BetterAmongUs.Helpers
{
	// Token: 0x020000C4 RID: 196
	
	
	internal static class IEnumerableExtension
	{
		// Token: 0x06000438 RID: 1080 RVA: 0x00019F80 File Offset: 0x00018180
		internal static IEnumerable<T> Shuffle< T>(this IEnumerable<T> collection)
		{
			List<T> list = collection.ToList<T>();
			int i = list.Count;
			while (i > 1)
			{
				i--;
				int num = IEnumerableExtension.rng.Next(i + 1);
				List<T> list2 = list;
				int index = i;
				List<T> list3 = list;
				int index2 = num;
				T value = list[num];
				T value2 = list[i];
				list2[index] = value;
				list3[index2] = value2;
			}
			return list;
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00019FF8 File Offset: 0x000181F8
		internal static T Random<T>(this IEnumerable<T> collection) where T : class
		{
			bool flag = collection == null || !collection.Any<T>();
			T result;
			if (flag)
			{
				result = default(T);
			}
			else
			{
				result = (from item in collection
				where item != null
				select item).Shuffle<T>().FirstOrDefault<T>();
			}
			return result;
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0001A05C File Offset: 0x0001825C
		internal static (T element, int index) RandomIndex<T>(this IEnumerable<T> collection) where T : class
		{
			bool flag = collection == null || !collection.Any<T>();
			ValueTuple<T, int> result;
			if (flag)
			{
				result = new ValueTuple<T, int>(default(T), -1);
			}
			else
			{
				List<ValueTuple<T, int>> list = (from x in collection.Select(( T item, int index) => new ValueTuple<T, int>(item, index))
				where x.Item1 != null
				select x).ToList<ValueTuple<T, int>>();
				bool flag2 = list.Count == 0;
				if (flag2)
				{
					result = new ValueTuple<T, int>(default(T), -1);
				}
				else
				{
					ValueTuple<T, int> valueTuple = list.Shuffle<ValueTuple<T, int>>().First<ValueTuple<T, int>>();
					result = new ValueTuple<T, int>(valueTuple.Item1, valueTuple.Item2);
				}
			}
			return result;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0001A12C File Offset: 0x0001832C
		internal static T Middle< T>(this IEnumerable<T> collection)
		{
			bool flag = collection == null || !collection.Any<T>();
			if (flag)
			{
				throw new InvalidOperationException("Collection cannot be null or empty.");
			}
			int count = collection.Count<T>() / 2;
			return collection.Skip(count).First<T>();
		}

		// Token: 0x0400015B RID: 347
		private static readonly Random rng = new Random();
	}
}
