using System;

namespace System.Collections
{
	// Token: 0x020009D5 RID: 2517
	public interface IStructuralEquatable
	{
		// Token: 0x06005D0F RID: 23823
		bool Equals(object other, IEqualityComparer comparer);

		// Token: 0x06005D10 RID: 23824
		int GetHashCode(IEqualityComparer comparer);
	}
}
