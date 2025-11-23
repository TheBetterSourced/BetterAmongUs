using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BetterAmongUs.Helpers
{
	// Token: 0x020000CB RID: 203
	internal static class ShuffleListExtension
	{
		// Token: 0x06000498 RID: 1176 RVA: 0x0001C214 File Offset: 0x0001A414
		
		internal static IEnumerable<T> Shuffle< T>(this IEnumerable<T> collection, Random random)
		{
			List<T> list = collection.ToList<T>();
			int i = list.Count;
			while (i > 1)
			{
				i--;
				int num = random.Next(i + 1);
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
	}
}
