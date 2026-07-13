using System;
using System.Text;

namespace System.Collections.Generic
{
	// Token: 0x02000A26 RID: 2598
	public static class KeyValuePair
	{
		// Token: 0x06005FE2 RID: 24546 RVA: 0x0013BA71 File Offset: 0x00139C71
		public static KeyValuePair<TKey, TValue> Create<TKey, TValue>(TKey key, TValue value)
		{
			return new KeyValuePair<TKey, TValue>(key, value);
		}

		// Token: 0x06005FE3 RID: 24547 RVA: 0x0013BA7C File Offset: 0x00139C7C
		internal static string PairToString(object key, object value)
		{
			StringBuilder stringBuilder = StringBuilderCache.Acquire(16);
			stringBuilder.Append('[');
			if (key != null)
			{
				stringBuilder.Append(key);
			}
			stringBuilder.Append(", ");
			if (value != null)
			{
				stringBuilder.Append(value);
			}
			stringBuilder.Append(']');
			return StringBuilderCache.GetStringAndRelease(stringBuilder);
		}
	}
}
