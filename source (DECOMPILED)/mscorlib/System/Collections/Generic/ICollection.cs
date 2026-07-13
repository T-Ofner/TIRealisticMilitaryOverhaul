using System;
using System.Runtime.CompilerServices;

namespace System.Collections.Generic
{
	// Token: 0x02000A4D RID: 2637
	[TypeDependency("System.SZArrayHelper")]
	public interface ICollection<T> : IEnumerable<T>, IEnumerable
	{
		// Token: 0x17001151 RID: 4433
		// (get) Token: 0x060060DA RID: 24794
		int Count { get; }

		// Token: 0x17001152 RID: 4434
		// (get) Token: 0x060060DB RID: 24795
		bool IsReadOnly { get; }

		// Token: 0x060060DC RID: 24796
		void Add(T item);

		// Token: 0x060060DD RID: 24797
		void Clear();

		// Token: 0x060060DE RID: 24798
		bool Contains(T item);

		// Token: 0x060060DF RID: 24799
		void CopyTo(T[] array, int arrayIndex);

		// Token: 0x060060E0 RID: 24800
		bool Remove(T item);
	}
}
