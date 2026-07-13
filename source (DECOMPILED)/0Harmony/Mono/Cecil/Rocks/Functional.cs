using System;
using System.Collections.Generic;

namespace Mono.Cecil.Rocks
{
	// Token: 0x0200042E RID: 1070
	internal static class Functional
	{
		// Token: 0x060016C4 RID: 5828 RVA: 0x000483A4 File Offset: 0x000465A4
		public static Func<A, R> Y<A, R>(Func<Func<A, R>, Func<A, R>> f)
		{
			Func<A, R> g = null;
			g = f((A a) => g(a));
			return g;
		}

		// Token: 0x060016C5 RID: 5829 RVA: 0x000483DC File Offset: 0x000465DC
		public static IEnumerable<TSource> Prepend<TSource>(this IEnumerable<TSource> source, TSource element)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			return Functional.PrependIterator<TSource>(source, element);
		}

		// Token: 0x060016C6 RID: 5830 RVA: 0x000483F3 File Offset: 0x000465F3
		private static IEnumerable<TSource> PrependIterator<TSource>(IEnumerable<TSource> source, TSource element)
		{
			yield return element;
			foreach (TSource tsource in source)
			{
				yield return tsource;
			}
			IEnumerator<TSource> enumerator = null;
			yield break;
			yield break;
		}
	}
}
