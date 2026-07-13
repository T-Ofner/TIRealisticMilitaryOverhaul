using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;

namespace System.Threading.Tasks
{
	// Token: 0x020004EC RID: 1260
	[DebuggerDisplay("Count = {Count}")]
	internal sealed class MultiProducerMultiConsumerQueue<T> : ConcurrentQueue<T>, IProducerConsumerQueue<T>, IEnumerable<T>, IEnumerable
	{
		// Token: 0x060039F2 RID: 14834 RVA: 0x000D20B4 File Offset: 0x000D02B4
		void IProducerConsumerQueue<T>.Enqueue(T item)
		{
			base.Enqueue(item);
		}

		// Token: 0x060039F3 RID: 14835 RVA: 0x000D20BD File Offset: 0x000D02BD
		bool IProducerConsumerQueue<T>.TryDequeue(out T result)
		{
			return base.TryDequeue(out result);
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x060039F4 RID: 14836 RVA: 0x000D20C6 File Offset: 0x000D02C6
		bool IProducerConsumerQueue<T>.IsEmpty
		{
			get
			{
				return base.IsEmpty;
			}
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x060039F5 RID: 14837 RVA: 0x000D20CE File Offset: 0x000D02CE
		int IProducerConsumerQueue<T>.Count
		{
			get
			{
				return base.Count;
			}
		}

		// Token: 0x060039F6 RID: 14838 RVA: 0x000D20CE File Offset: 0x000D02CE
		int IProducerConsumerQueue<T>.GetCountSafe(object syncObj)
		{
			return base.Count;
		}
	}
}
