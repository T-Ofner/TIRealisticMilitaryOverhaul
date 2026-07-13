using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x02000A41 RID: 2625
	internal sealed class Mscorlib_DictionaryDebugView<K, V>
	{
		// Token: 0x06006099 RID: 24729 RVA: 0x0013E3E0 File Offset: 0x0013C5E0
		public Mscorlib_DictionaryDebugView(IDictionary<K, V> dictionary)
		{
			if (dictionary == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.dictionary);
			}
			this.dict = dictionary;
		}

		// Token: 0x1700114E RID: 4430
		// (get) Token: 0x0600609A RID: 24730 RVA: 0x0013E3F8 File Offset: 0x0013C5F8
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public KeyValuePair<K, V>[] Items
		{
			get
			{
				KeyValuePair<K, V>[] array = new KeyValuePair<K, V>[this.dict.Count];
				this.dict.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x0400308F RID: 12431
		private IDictionary<K, V> dict;
	}
}
