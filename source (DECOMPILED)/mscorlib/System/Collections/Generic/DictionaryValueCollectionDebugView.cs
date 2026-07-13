using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x02000A36 RID: 2614
	internal sealed class DictionaryValueCollectionDebugView<TKey, TValue>
	{
		// Token: 0x06006075 RID: 24693 RVA: 0x0013E05C File Offset: 0x0013C25C
		public DictionaryValueCollectionDebugView(ICollection<TValue> collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			this._collection = collection;
		}

		// Token: 0x17001148 RID: 4424
		// (get) Token: 0x06006076 RID: 24694 RVA: 0x0013E07C File Offset: 0x0013C27C
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public TValue[] Items
		{
			get
			{
				TValue[] array = new TValue[this._collection.Count];
				this._collection.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x04003087 RID: 12423
		private readonly ICollection<TValue> _collection;
	}
}
