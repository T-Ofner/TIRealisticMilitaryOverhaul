using System;
using System.Runtime.CompilerServices;

namespace System.Collections.Generic
{
	// Token: 0x02000A50 RID: 2640
	[TypeDependency("System.SZArrayHelper")]
	public interface IEnumerable<out T> : IEnumerable
	{
		// Token: 0x060060EA RID: 24810
		IEnumerator<T> GetEnumerator();
	}
}
