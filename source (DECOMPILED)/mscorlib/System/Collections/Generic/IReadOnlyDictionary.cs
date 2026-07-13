using System;

namespace System.Collections.Generic
{
	// Token: 0x02000A55 RID: 2645
	public interface IReadOnlyDictionary<TKey, TValue> : IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
	{
		// Token: 0x060060F4 RID: 24820
		bool ContainsKey(TKey key);

		// Token: 0x060060F5 RID: 24821
		bool TryGetValue(TKey key, out TValue value);

		// Token: 0x17001159 RID: 4441
		TValue this[TKey key] { get; }

		// Token: 0x1700115A RID: 4442
		// (get) Token: 0x060060F7 RID: 24823
		IEnumerable<TKey> Keys { get; }

		// Token: 0x1700115B RID: 4443
		// (get) Token: 0x060060F8 RID: 24824
		IEnumerable<TValue> Values { get; }
	}
}
