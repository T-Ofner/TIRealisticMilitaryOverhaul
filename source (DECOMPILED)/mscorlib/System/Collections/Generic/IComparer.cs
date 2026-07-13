using System;

namespace System.Collections.Generic
{
	// Token: 0x02000A4E RID: 2638
	public interface IComparer<in T>
	{
		// Token: 0x060060E1 RID: 24801
		int Compare(T x, T y);
	}
}
