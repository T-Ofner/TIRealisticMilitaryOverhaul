using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x020003FA RID: 1018
public static class EnumerableExtensions
{
	// Token: 0x060014DC RID: 5340 RVA: 0x00065C44 File Offset: 0x00063E44
	public static T SelectRandomWeightedItem<T>(this IEnumerable<T> weightedList, Func<T, float> Selector, float totalWeight = -1f, float min = 1E-37f)
	{
		if (totalWeight < 0f)
		{
			totalWeight = weightedList.Sum<T>((T x) => Mathf.Max(min, Selector(x)));
		}
		if (totalWeight > 0f)
		{
			float num = TIUtilities.RandomFloatValue() * totalWeight;
			float num2 = 0f;
			Func<T, <>f__AnonymousType0<T, float>> <>9__1;
			var func;
			if ((func = <>9__1) == null)
			{
				func = (<>9__1 = (T weightedItem) => new
				{
					Value = weightedItem,
					Weight = Mathf.Max(min, Selector(weightedItem))
				});
			}
			foreach (var anon in weightedList.Select(func))
			{
				num2 += anon.Weight;
				if (num2 >= num)
				{
					return anon.Value;
				}
			}
		}
		return weightedList.LastOrDefault<T>();
	}

	// Token: 0x060014DD RID: 5341 RVA: 0x00065D14 File Offset: 0x00063F14
	public static IEnumerable<T> SelectRandomWeightedItems<T>(this IEnumerable<T> enumberable, Func<T, float> Selector, int count, bool doNotReplace = true)
	{
		if (count == 0)
		{
			return Enumerable.Empty<T>();
		}
		IEnumerable<T> enumerable = Enumerable.Empty<T>();
		List<ValueTuple<T, float>> list = new List<ValueTuple<T, float>>();
		float num = 0f;
		foreach (T t in enumberable)
		{
			list.Add(new ValueTuple<T, float>(t, num = Selector(t) + num));
		}
		if (list.Count == 0)
		{
			return Enumerable.Empty<T>();
		}
		HashSet<int> hashSet = null;
		if (doNotReplace)
		{
			hashSet = new HashSet<int>();
			count = Mathf.Min(count, list.Count);
		}
		int i = 0;
		while (i < count)
		{
			float num2 = TIUtilities.RandomFloatValue();
			float num3 = num2 * num;
			int num4 = 0;
			int num5 = list.Count - 1;
			int num6 = ((float)num5 * num2).Round();
			int num7 = 1;
			for (;;)
			{
				float num8 = 0f;
				if (num6 > 0)
				{
					num8 = list[num6 - 1].Item2;
				}
				float item = list[num6].Item2;
				if (num3 >= num8 && num3 <= item)
				{
					break;
				}
				if (num3 < num8)
				{
					num5 = num6;
				}
				else
				{
					num4 = num6;
				}
				int num9 = num6;
				num6 = num4 + ((float)(num5 - num4) / 2f).Round();
				if (num6 == num9)
				{
					if (num6 < num5)
					{
						num6++;
					}
					else
					{
						num6--;
					}
				}
				num7++;
			}
			if (!doNotReplace)
			{
				goto IL_015C;
			}
			if (!hashSet.Contains(num6))
			{
				hashSet.Add(num6);
				goto IL_015C;
			}
			i--;
			IL_0170:
			i++;
			continue;
			IL_015C:
			enumerable = enumerable.Append(list[num6].Item1);
			goto IL_0170;
		}
		return enumerable;
	}

	// Token: 0x060014DE RID: 5342 RVA: 0x00065EB0 File Offset: 0x000640B0
	public static T MaxBy<T, R>(this IEnumerable<T> en, Func<T, R> evaluate) where R : IComparable<R>
	{
		if (en != null && en.Any<T>())
		{
			return en.Select<T, Tuple<T, R>>((T t) => new Tuple<T, R>(t, evaluate(t))).Aggregate<Tuple<T, R>>(delegate(Tuple<T, R> max, Tuple<T, R> next)
			{
				R item = next.Item2;
				if (item.CompareTo(max.Item2) <= 0)
				{
					return max;
				}
				return next;
			}).Item1;
		}
		return default(T);
	}

	// Token: 0x060014DF RID: 5343 RVA: 0x00065F1C File Offset: 0x0006411C
	public static T MinBy<T, R>(this IEnumerable<T> en, Func<T, R> evaluate) where R : IComparable<R>
	{
		if (en != null && en.Any<T>())
		{
			return en.Select<T, Tuple<T, R>>((T t) => new Tuple<T, R>(t, evaluate(t))).Aggregate<Tuple<T, R>>(delegate(Tuple<T, R> max, Tuple<T, R> next)
			{
				R item = next.Item2;
				if (item.CompareTo(max.Item2) >= 0)
				{
					return max;
				}
				return next;
			}).Item1;
		}
		return default(T);
	}

	// Token: 0x060014E0 RID: 5344 RVA: 0x00065F88 File Offset: 0x00064188
	public static T SelectRandomItem<T>(this IList<T> collection)
	{
		if (collection.Count == 0)
		{
			return default(T);
		}
		return collection[TIUtilities.RandomRange(0, collection.Count)];
	}

	// Token: 0x060014E1 RID: 5345 RVA: 0x00065FBC File Offset: 0x000641BC
	public static T SelectRandomItem<T>(this T[] collection)
	{
		if (collection.Length == 0)
		{
			return default(T);
		}
		return collection[TIUtilities.RandomRange(0, collection.Length)];
	}

	// Token: 0x060014E2 RID: 5346 RVA: 0x00065FE8 File Offset: 0x000641E8
	public static T SelectRandomItem<T>(this IEnumerable<T> collection)
	{
		int num = collection.Count<T>();
		if (num == 0)
		{
			return default(T);
		}
		return collection.ElementAt<T>(TIUtilities.RandomRange(0, num));
	}

	// Token: 0x060014E3 RID: 5347 RVA: 0x00066016 File Offset: 0x00064216
	public static IEnumerable<T> SelectRandomItems<T>(this IEnumerable<T> collection, int count)
	{
		return collection.OrderBy<T, float>((T x) => TIUtilities.RandomFloatValue()).Take<T>(count);
	}

	// Token: 0x060014E4 RID: 5348 RVA: 0x00066043 File Offset: 0x00064243
	public static bool None<T>(this IEnumerable<T> collection, Func<T, bool> predicate)
	{
		return !collection.Any<T>(predicate);
	}

	// Token: 0x060014E5 RID: 5349 RVA: 0x0006604F File Offset: 0x0006424F
	public static bool NotAll<T>(this IEnumerable<T> collection, Func<T, bool> predicate)
	{
		return !collection.All<T>(predicate);
	}

	// Token: 0x060014E6 RID: 5350 RVA: 0x0006605B File Offset: 0x0006425B
	public static bool OnlySome<T>(this IEnumerable<T> collection, Func<T, bool> predicate)
	{
		return collection.Any<T>(predicate) && !collection.All<T>(predicate);
	}

	// Token: 0x060014E7 RID: 5351 RVA: 0x00066072 File Offset: 0x00064272
	public static bool AddUnique<T>(this List<T> list, T item)
	{
		if (!list.Contains(item))
		{
			list.Add(item);
			return true;
		}
		return false;
	}

	// Token: 0x060014E8 RID: 5352 RVA: 0x00066088 File Offset: 0x00064288
	public static void AddRangeUnique<T>(this List<T> list, List<T> items)
	{
		for (int i = 0; i < items.Count; i++)
		{
			if (!list.Contains(items[i]))
			{
				list.Add(items[i]);
			}
		}
	}

	// Token: 0x060014E9 RID: 5353 RVA: 0x000660C4 File Offset: 0x000642C4
	public static IEnumerable<ValueTuple<T, U>> ToCollection<T, U>(this Dictionary<T, IEnumerable<U>> dictionary)
	{
		return dictionary.Keys.Select<T, IEnumerable<ValueTuple<T, U>>>((T x) => dictionary[x].Select<U, ValueTuple<T, U>>((U y) => new ValueTuple<T, U>(x, y))).SelectMany<IEnumerable<ValueTuple<T, U>>, ValueTuple<T, U>>(([TupleElementNames(new string[] { "x", "y" })] IEnumerable<ValueTuple<T, U>> x) => x);
	}

	// Token: 0x060014EA RID: 5354 RVA: 0x0006611E File Offset: 0x0006431E
	public static IEnumerable<ValueTuple<T, U>> ToCollection<T, U>(this Dictionary<T, List<U>> dictionary)
	{
		return dictionary.ToEnumerableDictionary<T, U>().ToCollection<T, U>();
	}

	// Token: 0x060014EB RID: 5355 RVA: 0x0006612B File Offset: 0x0006432B
	public static IEnumerable<ValueTuple<T, U>> ToCollection<T, U>(this Dictionary<T, HashSet<U>> dictionary)
	{
		return dictionary.ToEnumerableDictionary<T, U>().ToCollection<T, U>();
	}

	// Token: 0x060014EC RID: 5356 RVA: 0x00066138 File Offset: 0x00064338
	public static List<T> Sort<T, U>(this List<T> list, Func<T, U> Evaluate) where U : IComparable
	{
		list.Sort(delegate(T a, T b)
		{
			U u = Evaluate(a);
			return u.CompareTo(Evaluate(b));
		});
		return list;
	}

	// Token: 0x060014ED RID: 5357 RVA: 0x00066165 File Offset: 0x00064365
	public static List<T> Sorted<T, U>(this IEnumerable<T> elements, Func<T, U> Evaluate) where U : IComparable
	{
		List<T> list = new List<T>(elements);
		list.Sort<T, U>(Evaluate);
		return list;
	}

	// Token: 0x060014EE RID: 5358 RVA: 0x00066175 File Offset: 0x00064375
	public static IEnumerable<T> Take_Random<T>(this IEnumerable<T> elements, int count)
	{
		return elements.OrderBy<T, float>((T x) => TIUtilities.RandomFloatValue()).Take<T>(count);
	}

	// Token: 0x060014EF RID: 5359 RVA: 0x000661A4 File Offset: 0x000643A4
	public static IEnumerable<T> BottomPercentage<T, U>(this IEnumerable<T> elements, Func<T, U> Evaluate, float percentage) where U : IComparable
	{
		List<T> list = elements.Sorted<T, U>(Evaluate);
		int num = ((float)elements.Count<T>() * percentage).RoundUp();
		return list.GetRange(0, num);
	}

	// Token: 0x060014F0 RID: 5360 RVA: 0x000661D0 File Offset: 0x000643D0
	public static IEnumerable<T> TopPercentage<T, U>(this IEnumerable<T> elements, Func<T, U> Evaluate, float percentage) where U : IComparable
	{
		List<T> list = elements.Sorted<T, U>(Evaluate);
		int num = ((float)elements.Count<T>() * percentage).RoundUp();
		int num2 = elements.Count<T>() - num;
		return list.GetRange(num2, num);
	}

	// Token: 0x060014F1 RID: 5361 RVA: 0x00066204 File Offset: 0x00064404
	public static float Product(this float[] elements, float emptyValue = 0f)
	{
		if (elements.Length == 0)
		{
			return emptyValue;
		}
		float num = elements[0];
		for (int i = 1; i < elements.Count<float>(); i++)
		{
			num *= elements[i];
		}
		return num;
	}

	// Token: 0x060014F2 RID: 5362 RVA: 0x00066234 File Offset: 0x00064434
	public static float Product(this List<float> elements, float emptyValue = 0f)
	{
		if (elements.Count == 0)
		{
			return emptyValue;
		}
		float num = elements[0];
		for (int i = 1; i < elements.Count<float>(); i++)
		{
			num *= elements[i];
		}
		return num;
	}
}
