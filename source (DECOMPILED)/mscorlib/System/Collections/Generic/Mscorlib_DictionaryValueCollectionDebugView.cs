using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x02000A40 RID: 2624
	internal sealed class Mscorlib_DictionaryValueCollectionDebugView<TKey, TValue>
	{
		// Token: 0x06006097 RID: 24727 RVA: 0x0013E39C File Offset: 0x0013C59C
		public Mscorlib_DictionaryValueCollectionDebugView(ICollection<TValue> collection)
		{
			if (collection == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.collection);
			}
			this.collection = collection;
		}

		// Token: 0x1700114D RID: 4429
		// (get) Token: 0x06006098 RID: 24728 RVA: 0x0013E3B4 File Offset: 0x0013C5B4
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public TValue[] Items
		{
			get
			{
				TValue[] array = new TValue[this.collection.Count];
				this.collection.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x0400308E RID: 12430
		private ICollection<TValue> collection;
	}
}
