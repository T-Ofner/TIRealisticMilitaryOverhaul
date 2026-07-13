using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ModestTree.Util;

namespace ModestTree
{
	// Token: 0x02000005 RID: 5
	public static class LinqExtensions
	{
		// Token: 0x06000035 RID: 53 RVA: 0x00002880 File Offset: 0x00000A80
		public static void ForEach<T>(this IEnumerable<T> first, Action<T> action)
		{
			foreach (T t in first)
			{
				action(t);
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000028C8 File Offset: 0x00000AC8
		public static IEnumerable<TSource> TakeUntilInclusive<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			foreach (TSource item in source)
			{
				yield return item;
				if (predicate(item))
				{
					yield break;
				}
				item = default(TSource);
			}
			IEnumerator<TSource> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000028DF File Offset: 0x00000ADF
		public static IEnumerable<T> TakeAllButLast<T>(this IEnumerable<T> source)
		{
			IEnumerator<T> it = source.GetEnumerator();
			bool hasRemainingItems = false;
			bool flag = true;
			T t = default(T);
			do
			{
				hasRemainingItems = it.MoveNext();
				if (hasRemainingItems)
				{
					if (!flag)
					{
						yield return t;
					}
					t = it.Current;
					flag = false;
				}
			}
			while (hasRemainingItems);
			yield break;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000028F0 File Offset: 0x00000AF0
		public static TSource OnlyOrDefault<TSource>(this IEnumerable<TSource> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			TSource[] array = source.Take<TSource>(2).ToArray<TSource>();
			if (array.Length != 1)
			{
				return default(TSource);
			}
			return array[0];
		}

		// Token: 0x06000039 RID: 57 RVA: 0x0000292F File Offset: 0x00000B2F
		public static IEnumerable<T> Reversed<T>(this IEnumerable<T> list)
		{
			return list.Reverse<T>();
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002937 File Offset: 0x00000B37
		public static IEnumerable<T> Prepend<T>(this IEnumerable<T> first, IEnumerable<T> second)
		{
			foreach (T t in second)
			{
				yield return t;
			}
			IEnumerator<T> enumerator = null;
			foreach (T t2 in first)
			{
				yield return t2;
			}
			enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x0000294E File Offset: 0x00000B4E
		public static bool HasAtLeast<T>(this IEnumerable<T> enumerable, int amount)
		{
			return enumerable.Take<T>(amount).Count<T>() == amount;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000295F File Offset: 0x00000B5F
		public static bool HasMoreThan<T>(this IEnumerable<T> enumerable, int amount)
		{
			return enumerable.HasAtLeast<T>(amount + 1);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x0000296A File Offset: 0x00000B6A
		public static bool HasLessThan<T>(this IEnumerable<T> enumerable, int amount)
		{
			return enumerable.HasAtMost<T>(amount - 1);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002975 File Offset: 0x00000B75
		public static bool HasAtMost<T>(this IEnumerable<T> enumerable, int amount)
		{
			return enumerable.Take<T>(amount + 1).Count<T>() <= amount;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000298B File Offset: 0x00000B8B
		public static bool IsEmpty<T>(this IEnumerable<T> enumerable)
		{
			return !enumerable.Any<T>();
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002998 File Offset: 0x00000B98
		public static IEnumerable<T> GetDuplicates<T>(this IEnumerable<T> list)
		{
			return from x in list
				group x by x into x
				where x.Skip<T>(1).Any<T>()
				select x.Key;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002A12 File Offset: 0x00000C12
		public static IEnumerable<T> ReplaceOrAppend<T>(this IEnumerable<T> enumerable, Predicate<T> match, T replacement)
		{
			bool replaced = false;
			foreach (T t in enumerable)
			{
				if (match(t))
				{
					replaced = true;
					yield return replacement;
				}
				else
				{
					yield return t;
				}
			}
			IEnumerator<T> enumerator = null;
			if (!replaced)
			{
				yield return replacement;
			}
			yield break;
			yield break;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002A30 File Offset: 0x00000C30
		public static IEnumerable<T> ToEnumerable<T>(this IEnumerator enumerator)
		{
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				yield return (T)((object)obj);
			}
			yield break;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002A40 File Offset: 0x00000C40
		public static IEnumerable<T> ToEnumerable<T>(this IEnumerator<T> enumerator)
		{
			while (enumerator.MoveNext())
			{
				T t = enumerator.Current;
				yield return t;
			}
			yield break;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002A50 File Offset: 0x00000C50
		public static HashSet<T> ToHashSet<T>(this IEnumerable<T> enumerable)
		{
			return new HashSet<T>(enumerable);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002A58 File Offset: 0x00000C58
		public static bool IsLength<T>(this IEnumerable<T> enumerable, int amount)
		{
			return enumerable.Take<T>(amount + 1).Count<T>() == amount;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002A6B File Offset: 0x00000C6B
		public static IEnumerable<T> Except<T>(this IEnumerable<T> list, T item)
		{
			return list.Except<T>(item.Yield<T>());
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002A7C File Offset: 0x00000C7C
		public static T GetSingle<T>(this object[] objectArray, bool required)
		{
			if (required)
			{
				return objectArray.Where<object>((object x) => x is T).Cast<T>().Single<T>();
			}
			return objectArray.Where<object>((object x) => x is T).Cast<T>().SingleOrDefault<T>();
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002AEB File Offset: 0x00000CEB
		public static IEnumerable<TSource> DistinctBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
		{
			return source.DistinctBy<TSource, TKey>(keySelector, null);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002AF5 File Offset: 0x00000CF5
		public static IEnumerable<TSource> DistinctBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey> comparer)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (keySelector == null)
			{
				throw new ArgumentNullException("keySelector");
			}
			return LinqExtensions.DistinctByImpl<TSource, TKey>(source, keySelector, comparer);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002B1B File Offset: 0x00000D1B
		private static IEnumerable<TSource> DistinctByImpl<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey> comparer)
		{
			HashSet<TKey> knownKeys = new HashSet<TKey>(comparer);
			foreach (TSource tsource in source)
			{
				if (knownKeys.Add(keySelector(tsource)))
				{
					yield return tsource;
				}
			}
			IEnumerator<TSource> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002B39 File Offset: 0x00000D39
		public static T Second<T>(this IEnumerable<T> list)
		{
			return list.Skip<T>(1).First<T>();
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002B47 File Offset: 0x00000D47
		public static T SecondOrDefault<T>(this IEnumerable<T> list)
		{
			return list.Skip<T>(1).FirstOrDefault<T>();
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002B58 File Offset: 0x00000D58
		public static int RemoveAll<T>(this LinkedList<T> list, Func<T, bool> predicate)
		{
			int num = 0;
			LinkedListNode<T> linkedListNode = list.First;
			while (linkedListNode != null)
			{
				if (predicate(linkedListNode.Value))
				{
					LinkedListNode<T> linkedListNode2 = linkedListNode;
					linkedListNode = linkedListNode.Next;
					list.Remove(linkedListNode2);
					num++;
				}
				else
				{
					linkedListNode = linkedListNode.Next;
				}
			}
			return num;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002BA0 File Offset: 0x00000DA0
		public static bool ContainsItem<T>(this IEnumerable<T> list, T value)
		{
			return list.Where<T>((T x) => object.Equals(x, value)).Any<T>();
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002BD1 File Offset: 0x00000DD1
		public static IEnumerable<T> Zipper<A, B, T>(this IEnumerable<A> seqA, IEnumerable<B> seqB, Func<A, B, T> func)
		{
			using (IEnumerator<A> iteratorA = seqA.GetEnumerator())
			{
				using (IEnumerator<B> iteratorB = seqB.GetEnumerator())
				{
					for (;;)
					{
						bool flag = !iteratorA.MoveNext();
						bool flag2 = !iteratorB.MoveNext();
						Assert.That(flag == flag2, "Given collections have different length in Zip operator");
						if (flag || flag2)
						{
							break;
						}
						yield return func(iteratorA.Current, iteratorB.Current);
					}
				}
				IEnumerator<B> iteratorB = null;
			}
			IEnumerator<A> iteratorA = null;
			yield break;
			yield break;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002BEF File Offset: 0x00000DEF
		public static IEnumerable<ValuePair<A, B>> Zipper<A, B>(this IEnumerable<A> seqA, IEnumerable<B> seqB)
		{
			return seqA.Zipper<A, B, ValuePair<A, B>>(seqB, new Func<A, B, ValuePair<A, B>>(ValuePair.New<A, B>));
		}
	}
}
