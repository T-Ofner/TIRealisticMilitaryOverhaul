using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x020009D1 RID: 2513
	[ComVisible(true)]
	public interface IEqualityComparer
	{
		// Token: 0x06005D00 RID: 23808
		bool Equals(object x, object y);

		// Token: 0x06005D01 RID: 23809
		int GetHashCode(object obj);
	}
}
