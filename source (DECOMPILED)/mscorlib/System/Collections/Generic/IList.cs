using System;
using System.Runtime.CompilerServices;

namespace System.Collections.Generic
{
	// Token: 0x02000A53 RID: 2643
	[TypeDependency("System.SZArrayHelper")]
	public interface IList<T> : ICollection<T>, IEnumerable<T>, IEnumerable
	{
		// Token: 0x17001157 RID: 4439
		T this[int index] { get; set; }

		// Token: 0x060060F0 RID: 24816
		int IndexOf(T item);

		// Token: 0x060060F1 RID: 24817
		void Insert(int index, T item);

		// Token: 0x060060F2 RID: 24818
		void RemoveAt(int index);
	}
}
