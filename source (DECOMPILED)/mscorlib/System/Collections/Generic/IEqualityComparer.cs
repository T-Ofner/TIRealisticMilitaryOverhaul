using System;

namespace System.Collections.Generic
{
	// Token: 0x02000A52 RID: 2642
	public interface IEqualityComparer<in T>
	{
		// Token: 0x060060EC RID: 24812
		bool Equals(T x, T y);

		// Token: 0x060060ED RID: 24813
		int GetHashCode(T obj);
	}
}
