using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Collections.Concurrent
{
	// Token: 0x0200046B RID: 1131
	[NullableContext(1)]
	[Nullable(0)]
	internal static class ConcurrentExtensions
	{
		// Token: 0x060018CD RID: 6349 RVA: 0x00051A54 File Offset: 0x0004FC54
		public static void Clear<[Nullable(2)] T>(this ConcurrentBag<T> bag)
		{
			ThrowHelper.ThrowIfArgumentNull(bag, "bag", null);
			T t;
			while (bag.TryTake(out t))
			{
			}
		}

		// Token: 0x060018CE RID: 6350 RVA: 0x00051A78 File Offset: 0x0004FC78
		public static void Clear<[Nullable(2)] T>(this ConcurrentQueue<T> queue)
		{
			ThrowHelper.ThrowIfArgumentNull(queue, "queue", null);
			T t;
			while (queue.TryDequeue(out t))
			{
			}
		}

		// Token: 0x060018CF RID: 6351 RVA: 0x00051A9C File Offset: 0x0004FC9C
		public static TValue AddOrUpdate<TKey, [Nullable(2)] TValue, [Nullable(2)] TArg>(this ConcurrentDictionary<TKey, TValue> dict, TKey key, Func<TKey, TArg, TValue> addValueFactory, Func<TKey, TValue, TArg, TValue> updateValueFactory, TArg factoryArgument)
		{
			ThrowHelper.ThrowIfArgumentNull(dict, "dict", null);
			return dict.AddOrUpdate(key, ([Nullable(1)] TKey k) => addValueFactory(k, factoryArgument), ([Nullable(1)] TKey k, TValue v) => updateValueFactory(k, v, factoryArgument));
		}

		// Token: 0x060018D0 RID: 6352 RVA: 0x00051AF0 File Offset: 0x0004FCF0
		public static TValue GetOrAdd<TKey, [Nullable(2)] TValue, [Nullable(2)] TArg>(this ConcurrentDictionary<TKey, TValue> dict, TKey key, Func<TKey, TArg, TValue> valueFactory, TArg factoryArgument)
		{
			ThrowHelper.ThrowIfArgumentNull(dict, "dict", null);
			return dict.GetOrAdd(key, ([Nullable(1)] TKey k) => valueFactory(k, factoryArgument));
		}

		// Token: 0x060018D1 RID: 6353 RVA: 0x00051B30 File Offset: 0x0004FD30
		public static bool TryRemove<TKey, [Nullable(2)] TValue>(this ConcurrentDictionary<TKey, TValue> dict, [Nullable(new byte[] { 0, 1, 1 })] KeyValuePair<TKey, TValue> item)
		{
			ThrowHelper.ThrowIfArgumentNull(dict, "dict", null);
			TValue value;
			if (!dict.TryRemove(item.Key, out value))
			{
				return false;
			}
			if (EqualityComparer<TValue>.Default.Equals(item.Value, value))
			{
				return true;
			}
			dict.AddOrUpdate(item.Key, ([Nullable(1)] TKey _) => value, ([Nullable(1)] TKey _, TValue _) => value);
			return false;
		}
	}
}
