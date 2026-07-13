using System;

namespace System.Collections.Generic
{
	// Token: 0x02000A28 RID: 2600
	internal static class IntrospectiveSortUtilities
	{
		// Token: 0x06005FE9 RID: 24553 RVA: 0x0013BB24 File Offset: 0x00139D24
		internal static int FloorLog2(int n)
		{
			int num = 0;
			while (n >= 1)
			{
				num++;
				n /= 2;
			}
			return num;
		}

		// Token: 0x06005FEA RID: 24554 RVA: 0x0013BB43 File Offset: 0x00139D43
		internal static void ThrowOrIgnoreBadComparer(object comparer)
		{
			throw new ArgumentException(SR.Format("Unable to sort because the IComparer.Compare() method returns inconsistent results. Either a value does not compare equal to itself, or one value repeatedly compared to another value yields different results. IComparer: '{0}'.", comparer));
		}

		// Token: 0x0400305B RID: 12379
		internal const int IntrosortSizeThreshold = 16;
	}
}
