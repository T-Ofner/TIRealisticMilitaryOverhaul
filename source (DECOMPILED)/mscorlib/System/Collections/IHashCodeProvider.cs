using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x020009D2 RID: 2514
	[ComVisible(true)]
	[Obsolete("Please use IEqualityComparer instead.")]
	public interface IHashCodeProvider
	{
		// Token: 0x06005D02 RID: 23810
		int GetHashCode(object obj);
	}
}
