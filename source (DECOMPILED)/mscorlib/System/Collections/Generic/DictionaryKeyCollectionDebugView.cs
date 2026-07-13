using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x02000A35 RID: 2613
	internal sealed class DictionaryKeyCollectionDebugView<TKey, TValue>
	{
		// Token: 0x06006073 RID: 24691 RVA: 0x0013E010 File Offset: 0x0013C210
		public DictionaryKeyCollectionDebugView(ICollection<TKey> collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			this._collection = collection;
		}

		// Token: 0x17001147 RID: 4423
		// (get) Token: 0x06006074 RID: 24692 RVA: 0x0013E030 File Offset: 0x0013C230
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public TKey[] Items
		{
			get
			{
				TKey[] array = new TKey[this._collection.Count];
				this._collection.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x04003086 RID: 12422
		private readonly ICollection<TKey> _collection;
	}
}
