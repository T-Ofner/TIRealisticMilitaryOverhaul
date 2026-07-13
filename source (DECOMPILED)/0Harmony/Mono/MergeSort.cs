using System;
using System.Collections.Generic;

namespace Mono
{
	// Token: 0x020001BE RID: 446
	internal class MergeSort<T>
	{
		// Token: 0x06000788 RID: 1928 RVA: 0x00018999 File Offset: 0x00016B99
		private MergeSort(T[] elements, IComparer<T> comparer)
		{
			this.elements = elements;
			this.buffer = new T[elements.Length];
			Array.Copy(this.elements, this.buffer, elements.Length);
			this.comparer = comparer;
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x000189D1 File Offset: 0x00016BD1
		public static void Sort(T[] source, IComparer<T> comparer)
		{
			MergeSort<T>.Sort(source, 0, source.Length, comparer);
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x000189DE File Offset: 0x00016BDE
		public static void Sort(T[] source, int start, int length, IComparer<T> comparer)
		{
			new MergeSort<T>(source, comparer).Sort(start, length);
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x000189EE File Offset: 0x00016BEE
		private void Sort(int start, int length)
		{
			this.TopDownSplitMerge(this.buffer, this.elements, start, length);
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00018A04 File Offset: 0x00016C04
		private void TopDownSplitMerge(T[] a, T[] b, int start, int end)
		{
			if (end - start < 2)
			{
				return;
			}
			int num = (end + start) / 2;
			this.TopDownSplitMerge(b, a, start, num);
			this.TopDownSplitMerge(b, a, num, end);
			this.TopDownMerge(a, b, start, num, end);
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x00018A44 File Offset: 0x00016C44
		private void TopDownMerge(T[] a, T[] b, int start, int middle, int end)
		{
			int num = start;
			int num2 = middle;
			for (int i = start; i < end; i++)
			{
				if (num < middle && (num2 >= end || this.comparer.Compare(a[num], a[num2]) <= 0))
				{
					b[i] = a[num++];
				}
				else
				{
					b[i] = a[num2++];
				}
			}
		}

		// Token: 0x04000251 RID: 593
		private readonly T[] elements;

		// Token: 0x04000252 RID: 594
		private readonly T[] buffer;

		// Token: 0x04000253 RID: 595
		private readonly IComparer<T> comparer;
	}
}
