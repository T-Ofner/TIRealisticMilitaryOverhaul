using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x02000A3E RID: 2622
	internal sealed class Mscorlib_CollectionDebugView<T>
	{
		// Token: 0x06006093 RID: 24723 RVA: 0x0013E313 File Offset: 0x0013C513
		public Mscorlib_CollectionDebugView(ICollection<T> collection)
		{
			if (collection == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.collection);
			}
			this.collection = collection;
		}

		// Token: 0x1700114B RID: 4427
		// (get) Token: 0x06006094 RID: 24724 RVA: 0x0013E32C File Offset: 0x0013C52C
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items
		{
			get
			{
				T[] array = new T[this.collection.Count];
				this.collection.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x0400308C RID: 12428
		private ICollection<T> collection;
	}
}
