using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020003FB RID: 1019
public static class DictionaryExtensions
{
	// Token: 0x060014F3 RID: 5363 RVA: 0x0006626F File Offset: 0x0006446F
	public static string ToDetailedString<T, V>(this Dictionary<T, V> dict)
	{
		return string.Join("; ", dict.Select<KeyValuePair<T, V>, string>((KeyValuePair<T, V> x) => string.Format("{0}: {1}", x.Key, x.Value)));
	}

	// Token: 0x060014F4 RID: 5364 RVA: 0x000662A0 File Offset: 0x000644A0
	public static Dictionary<T, IEnumerable<U>> ToEnumerableDictionary<T, U>(this Dictionary<T, List<U>> dictionary)
	{
		return dictionary.Keys.ToDictionary<T, T, IEnumerable<U>>((T x) => x, (T x) => dictionary[x]);
	}

	// Token: 0x060014F5 RID: 5365 RVA: 0x000662F8 File Offset: 0x000644F8
	public static Dictionary<T, IEnumerable<U>> ToEnumerableDictionary<T, U>(this Dictionary<T, HashSet<U>> dictionary)
	{
		return dictionary.Keys.ToDictionary<T, T, IEnumerable<U>>((T x) => x, (T x) => dictionary[x]);
	}

	// Token: 0x060014F6 RID: 5366 RVA: 0x00066350 File Offset: 0x00064550
	public static Dictionary<U, T> Inverted<T, U>(this Dictionary<T, IEnumerable<U>> dictionary)
	{
		Dictionary<U, T> dictionary2 = new Dictionary<U, T>();
		foreach (T t in dictionary.Keys)
		{
			foreach (U u in dictionary[t])
			{
				dictionary2.Add(u, t);
			}
		}
		return dictionary2;
	}

	// Token: 0x060014F7 RID: 5367 RVA: 0x000663E4 File Offset: 0x000645E4
	public static Dictionary<U, T> Inverted<T, U>(this Dictionary<T, List<U>> dictionary)
	{
		return dictionary.ToEnumerableDictionary<T, U>().Inverted<T, U>();
	}

	// Token: 0x060014F8 RID: 5368 RVA: 0x000663F4 File Offset: 0x000645F4
	public static Dictionary<K, V> CorrectEnumKeyedDictionary<K, V>(this Dictionary<K, V> dictionary, V defaultValue = default(V)) where K : Enum
	{
		foreach (object obj in Enum.GetValues(typeof(K)))
		{
			K k = (K)((object)obj);
			if (!dictionary.ContainsKey(k))
			{
				dictionary.Add(k, defaultValue);
			}
		}
		return dictionary;
	}
}
