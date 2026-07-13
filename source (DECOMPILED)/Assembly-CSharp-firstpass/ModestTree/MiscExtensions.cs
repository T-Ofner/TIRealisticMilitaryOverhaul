using System;
using System.Collections.Generic;
using System.Linq;

namespace ModestTree
{
	// Token: 0x02000007 RID: 7
	public static class MiscExtensions
	{
		// Token: 0x06000058 RID: 88 RVA: 0x00002C54 File Offset: 0x00000E54
		public static string Fmt(this string s, params object[] args)
		{
			return string.Format(s, args);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002C5D File Offset: 0x00000E5D
		public static IEnumerable<T> Yield<T>(this T item)
		{
			yield return item;
			yield break;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002C6D File Offset: 0x00000E6D
		public static string Join(this IEnumerable<string> values, string separator)
		{
			return string.Join(separator, values.ToArray<string>());
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002C7B File Offset: 0x00000E7B
		public static void RemoveWithConfirm<T>(this IList<T> list, T item)
		{
			Assert.That(list.Remove(item));
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002C89 File Offset: 0x00000E89
		public static void RemoveWithConfirm<T>(this LinkedList<T> list, T item)
		{
			Assert.That(list.Remove(item));
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002C97 File Offset: 0x00000E97
		public static void RemoveWithConfirm<TKey, TVal>(this IDictionary<TKey, TVal> dictionary, TKey key)
		{
			Assert.That(dictionary.Remove(key));
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002CA5 File Offset: 0x00000EA5
		public static void RemoveWithConfirm<T>(this HashSet<T> set, T item)
		{
			Assert.That(set.Remove(item));
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002CB3 File Offset: 0x00000EB3
		public static TVal GetValueAndRemove<TKey, TVal>(this IDictionary<TKey, TVal> dictionary, TKey key)
		{
			TVal tval = dictionary[key];
			dictionary.RemoveWithConfirm(key);
			return tval;
		}
	}
}
