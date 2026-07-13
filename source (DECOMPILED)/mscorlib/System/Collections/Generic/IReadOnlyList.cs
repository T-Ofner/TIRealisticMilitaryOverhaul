using System;
using System.Runtime.CompilerServices;

namespace System.Collections.Generic
{
	// Token: 0x02000A56 RID: 2646
	[TypeDependency("System.SZArrayHelper")]
	public interface IReadOnlyList<out T> : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
	{
		// Token: 0x1700115C RID: 4444
		T this[int index] { get; }
	}
}
