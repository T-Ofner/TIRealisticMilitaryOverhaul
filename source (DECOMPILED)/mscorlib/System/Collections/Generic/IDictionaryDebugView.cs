using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x02000A34 RID: 2612
	internal sealed class IDictionaryDebugView<K, V>
	{
		// Token: 0x06006071 RID: 24689 RVA: 0x0013DFC6 File Offset: 0x0013C1C6
		public IDictionaryDebugView(IDictionary<K, V> dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			this._dict = dictionary;
		}

		// Token: 0x17001146 RID: 4422
		// (get) Token: 0x06006072 RID: 24690 RVA: 0x0013DFE4 File Offset: 0x0013C1E4
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public KeyValuePair<K, V>[] Items
		{
			get
			{
				KeyValuePair<K, V>[] array = new KeyValuePair<K, V>[this._dict.Count];
				this._dict.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x04003085 RID: 12421
		private readonly IDictionary<K, V> _dict;
	}
}
