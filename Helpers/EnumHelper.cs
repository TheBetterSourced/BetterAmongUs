using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BetterAmongUs.Helpers
{
	// Token: 0x020000C2 RID: 194
	
	
	internal static class EnumHelper
	{
		// Token: 0x06000433 RID: 1075 RVA: 0x00019E40 File Offset: 0x00018040
		internal static T[] GetAllValues< T>() where T : Enum
		{
			return Enum.GetValues(typeof(T)) as T[];
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00019E68 File Offset: 0x00018068
		internal static string[] GetAllNames< T>() where T : Enum
		{
			return Enum.GetNames(typeof(T));
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00019E8C File Offset: 0x0001808C
		internal static List<TEnum[]> Achunk< TEnum>(int chunkSize, bool shuffle = false, Func<TEnum, bool> exclude = null) where TEnum : Enum
		{
			List<TEnum[]> list = new List<TEnum[]>();
			TEnum[] array = EnumHelper.GetAllValues<TEnum>();
			Random random = new Random();
			if (shuffle)
			{
				array = array.Shuffle(random).ToArray<TEnum>();
			}
			bool flag = exclude != null;
			if (flag)
			{
				array = array.Where(exclude).ToArray<TEnum>();
			}
			for (int i = 0; i < array.Length; i += chunkSize)
			{
				TEnum[] array2 = new TEnum[Math.Min(chunkSize, array.Length - i)];
				Array.Copy(array, i, array2, 0, array2.Length);
				list.Add(array2);
			}
			return list;
		}
	}
}
