using System;
using System.Collections.Generic;

// Token: 0x020003FE RID: 1022
public static class IntListExtension
{
	// Token: 0x060014FB RID: 5371 RVA: 0x00066504 File Offset: 0x00064704
	public static List<int> GetBitIndices(this int value)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < 32; i++)
		{
			if ((value & (1 << i)) != 0)
			{
				list.Add(i);
			}
		}
		return list;
	}
}
