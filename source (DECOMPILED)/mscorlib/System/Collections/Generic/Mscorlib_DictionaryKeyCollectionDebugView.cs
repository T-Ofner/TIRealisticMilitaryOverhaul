using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x02000A3F RID: 2623
	internal sealed class Mscorlib_DictionaryKeyCollectionDebugView<TKey, TValue>
	{
		// Token: 0x06006095 RID: 24725 RVA: 0x0013E358 File Offset: 0x0013C558
		public Mscorlib_DictionaryKeyCollectionDebugView(ICollection<TKey> collection)
		{
			if (collection == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.collection);
			}
			this.collection = collection;
		}

		// Token: 0x1700114C RID: 4428
		// (get) Token: 0x06006096 RID: 24726 RVA: 0x0013E370 File Offset: 0x0013C570
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public TKey[] Items
		{
			get
			{
				TKey[] array = new TKey[this.collection.Count];
				this.collection.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x0400308D RID: 12429
		private ICollection<TKey> collection;
	}
}
