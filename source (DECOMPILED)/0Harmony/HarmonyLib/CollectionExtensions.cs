using System;
using System.Collections.Generic;
using System.Linq;

namespace HarmonyLib
{
	// Token: 0x020001A8 RID: 424
	public static class CollectionExtensions
	{
		// Token: 0x06000721 RID: 1825 RVA: 0x00017304 File Offset: 0x00015504
		public static void Do<T>(this IEnumerable<T> sequence, Action<T> action)
		{
			if (sequence == null)
			{
				return;
			}
			foreach (T t in sequence)
			{
				action(t);
			}
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00017332 File Offset: 0x00015532
		public static void DoIf<T>(this IEnumerable<T> sequence, Func<T, bool> condition, Action<T> action)
		{
			sequence.Where<T>(condition).Do<T>(action);
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00017341 File Offset: 0x00015541
		public static IEnumerable<T> AddItem<T>(this IEnumerable<T> sequence, T item)
		{
			return (sequence ?? Array.Empty<T>()).Concat<T>(new T[] { item });
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00017360 File Offset: 0x00015560
		public static T[] AddToArray<T>(this T[] sequence, T item)
		{
			return sequence.AddItem(item).ToArray<T>();
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00017370 File Offset: 0x00015570
		public static T[] AddRangeToArray<T>(this T[] sequence, T[] items)
		{
			List<T> list = new List<T>();
			list.AddRange(sequence ?? Enumerable.Empty<T>());
			list.AddRange(items);
			return list.ToArray();
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x000173A0 File Offset: 0x000155A0
		internal static Dictionary<K, V> Merge<K, V>(this IEnumerable<KeyValuePair<K, V>> firstDict, params IEnumerable<KeyValuePair<K, V>>[] otherDicts)
		{
			Dictionary<K, V> dictionary = new Dictionary<K, V>();
			foreach (KeyValuePair<K, V> keyValuePair in firstDict)
			{
				dictionary[keyValuePair.Key] = keyValuePair.Value;
			}
			foreach (IEnumerable<KeyValuePair<K, V>> enumerable in otherDicts)
			{
				foreach (KeyValuePair<K, V> keyValuePair2 in enumerable)
				{
					dictionary[keyValuePair2.Key] = keyValuePair2.Value;
				}
			}
			return dictionary;
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00017464 File Offset: 0x00015664
		internal static Dictionary<K, V> TransformKeys<K, V>(this Dictionary<K, V> origDict, Func<K, K> transform)
		{
			Dictionary<K, V> dictionary = new Dictionary<K, V>();
			foreach (KeyValuePair<K, V> keyValuePair in origDict)
			{
				dictionary.Add(transform(keyValuePair.Key), keyValuePair.Value);
			}
			return dictionary;
		}
	}
}
