using System;
using System.Diagnostics;

namespace System.Collections.Concurrent
{
	// Token: 0x02000A06 RID: 2566
	internal sealed class IProducerConsumerCollectionDebugView<T>
	{
		// Token: 0x06005F55 RID: 24405 RVA: 0x0013A7B2 File Offset: 0x001389B2
		public IProducerConsumerCollectionDebugView(IProducerConsumerCollection<T> collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			this._collection = collection;
		}

		// Token: 0x17001101 RID: 4353
		// (get) Token: 0x06005F56 RID: 24406 RVA: 0x0013A7CF File Offset: 0x001389CF
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items
		{
			get
			{
				return this._collection.ToArray();
			}
		}

		// Token: 0x0400300D RID: 12301
		private readonly IProducerConsumerCollection<T> _collection;
	}
}
