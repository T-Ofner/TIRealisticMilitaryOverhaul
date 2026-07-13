using System;

namespace System.Collections.Generic
{
	// Token: 0x02000A4F RID: 2639
	public interface IDictionary<TKey, TValue> : ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
	{
		// Token: 0x17001153 RID: 4435
		TValue this[TKey key] { get; set; }

		// Token: 0x17001154 RID: 4436
		// (get) Token: 0x060060E4 RID: 24804
		ICollection<TKey> Keys { get; }

		// Token: 0x17001155 RID: 4437
		// (get) Token: 0x060060E5 RID: 24805
		ICollection<TValue> Values { get; }

		// Token: 0x060060E6 RID: 24806
		bool ContainsKey(TKey key);

		// Token: 0x060060E7 RID: 24807
		void Add(TKey key, TValue value);

		// Token: 0x060060E8 RID: 24808
		bool Remove(TKey key);

		// Token: 0x060060E9 RID: 24809
		bool TryGetValue(TKey key, out TValue value);
	}
}
