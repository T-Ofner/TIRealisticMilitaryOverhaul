using System;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x02000A42 RID: 2626
	internal sealed class Mscorlib_KeyedCollectionDebugView<K, T>
	{
		// Token: 0x0600609B RID: 24731 RVA: 0x0013E424 File Offset: 0x0013C624
		public Mscorlib_KeyedCollectionDebugView(KeyedCollection<K, T> keyedCollection)
		{
			if (keyedCollection == null)
			{
				throw new ArgumentNullException("keyedCollection");
			}
			this.kc = keyedCollection;
		}

		// Token: 0x1700114F RID: 4431
		// (get) Token: 0x0600609C RID: 24732 RVA: 0x0013E444 File Offset: 0x0013C644
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items
		{
			get
			{
				T[] array = new T[this.kc.Count];
				this.kc.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x04003090 RID: 12432
		private KeyedCollection<K, T> kc;
	}
}
