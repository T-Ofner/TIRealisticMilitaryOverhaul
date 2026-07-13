using System;
using System.Collections.Generic;

// Token: 0x020003FF RID: 1023
public static class BitIndexListExtension
{
	// Token: 0x060014FC RID: 5372 RVA: 0x00066538 File Offset: 0x00064738
	public static int ToIntFromBitIndices(this List<int> bitIndices)
	{
		if (bitIndices == null || bitIndices.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (int num2 in bitIndices)
		{
			if (num2 >= 0 && num2 < 32)
			{
				num |= 1 << num2;
			}
		}
		return num;
	}
}
