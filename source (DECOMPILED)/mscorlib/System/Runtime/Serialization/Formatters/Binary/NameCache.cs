using System;
using System.Collections.Concurrent;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000741 RID: 1857
	internal sealed class NameCache
	{
		// Token: 0x06004D17 RID: 19735 RVA: 0x0011693C File Offset: 0x00114B3C
		internal object GetCachedValue(string name)
		{
			this.name = name;
			object obj;
			if (!NameCache.ht.TryGetValue(name, out obj))
			{
				return null;
			}
			return obj;
		}

		// Token: 0x06004D18 RID: 19736 RVA: 0x00116962 File Offset: 0x00114B62
		internal void SetCachedValue(object value)
		{
			NameCache.ht[this.name] = value;
		}

		// Token: 0x04002964 RID: 10596
		private static ConcurrentDictionary<string, object> ht = new ConcurrentDictionary<string, object>();

		// Token: 0x04002965 RID: 10597
		private string name;
	}
}
