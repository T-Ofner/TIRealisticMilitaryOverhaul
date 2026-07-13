using System;
using System.Collections.Generic;

namespace System.Collections.Concurrent
{
	// Token: 0x02000A05 RID: 2565
	public interface IProducerConsumerCollection<T> : IEnumerable<T>, IEnumerable, ICollection
	{
		// Token: 0x06005F51 RID: 24401
		void CopyTo(T[] array, int index);

		// Token: 0x06005F52 RID: 24402
		bool TryAdd(T item);

		// Token: 0x06005F53 RID: 24403
		bool TryTake(out T item);

		// Token: 0x06005F54 RID: 24404
		T[] ToArray();
	}
}
