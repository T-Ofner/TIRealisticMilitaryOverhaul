using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace System.Collections.Concurrent
{
	// Token: 0x020009FC RID: 2556
	internal sealed class IDictionaryDebugView<K, V>
	{
		// Token: 0x06005F02 RID: 24322 RVA: 0x00139294 File Offset: 0x00137494
		public IDictionaryDebugView(IDictionary<K, V> dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			this._dictionary = dictionary;
		}

		// Token: 0x170010F2 RID: 4338
		// (get) Token: 0x06005F03 RID: 24323 RVA: 0x001392B4 File Offset: 0x001374B4
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public KeyValuePair<K, V>[] Items
		{
			get
			{
				KeyValuePair<K, V>[] array = new KeyValuePair<K, V>[this._dictionary.Count];
				this._dictionary.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x04002FE6 RID: 12262
		private readonly IDictionary<K, V> _dictionary;
	}
}
