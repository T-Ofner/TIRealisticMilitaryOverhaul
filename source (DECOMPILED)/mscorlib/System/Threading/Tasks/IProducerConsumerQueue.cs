using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Threading.Tasks
{
	// Token: 0x020004EB RID: 1259
	internal interface IProducerConsumerQueue<T> : IEnumerable<T>, IEnumerable
	{
		// Token: 0x060039ED RID: 14829
		void Enqueue(T item);

		// Token: 0x060039EE RID: 14830
		bool TryDequeue(out T result);

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x060039EF RID: 14831
		bool IsEmpty { get; }

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x060039F0 RID: 14832
		int Count { get; }

		// Token: 0x060039F1 RID: 14833
		int GetCountSafe(object syncObj);
	}
}
