using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007EF RID: 2031
	public static class ListExtensions
	{
		// Token: 0x06004995 RID: 18837 RVA: 0x001ECF14 File Offset: 0x001EB114
		public static T GetElement<T>(this List<T> list, Func<T, bool> cmp) where T : class
		{
			foreach (T t in list)
			{
				if (cmp(t))
				{
					return t;
				}
			}
			return default(T);
		}

		// Token: 0x06004996 RID: 18838 RVA: 0x001ECF74 File Offset: 0x001EB174
		public static List<T> Shuffle<T>(this List<T> collection)
		{
			int count = collection.Count;
			for (int i = 0; i < count - 1; i++)
			{
				int num = TIUtilities.RandomRange(i, count);
				T t = collection[i];
				collection[i] = collection[num];
				collection[num] = t;
			}
			return collection;
		}

		// Token: 0x06004997 RID: 18839 RVA: 0x001ECFC0 File Offset: 0x001EB1C0
		public static List<T> AddSizeItemsToDefault<T>(this List<T> list, int newSize, T defaultValue = default(T))
		{
			if (list.Count < newSize)
			{
				for (int i = list.Count - 1; i < newSize; i++)
				{
					if (i > 0)
					{
						list.Add(list[i - 1]);
					}
					else if (i == 0)
					{
						list.Add(defaultValue);
					}
				}
			}
			return list;
		}
	}
}
