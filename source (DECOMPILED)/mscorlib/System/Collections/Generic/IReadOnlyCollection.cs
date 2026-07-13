using System;
using System.Runtime.CompilerServices;

namespace System.Collections.Generic
{
	// Token: 0x02000A54 RID: 2644
	[TypeDependency("System.SZArrayHelper")]
	public interface IReadOnlyCollection<out T> : IEnumerable<T>, IEnumerable
	{
		// Token: 0x17001158 RID: 4440
		// (get) Token: 0x060060F3 RID: 24819
		int Count { get; }
	}
}
