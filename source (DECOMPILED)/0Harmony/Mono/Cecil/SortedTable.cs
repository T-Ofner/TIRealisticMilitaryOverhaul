using System;
using System.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x020001DA RID: 474
	internal abstract class SortedTable<TRow> : MetadataTable<TRow>, IComparer<TRow> where TRow : struct
	{
		// Token: 0x060009A5 RID: 2469 RVA: 0x00021ABC File Offset: 0x0001FCBC
		public sealed override void Sort()
		{
			MergeSort<TRow>.Sort(this.rows, 0, this.length, this);
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x00021AD1 File Offset: 0x0001FCD1
		protected static int Compare(uint x, uint y)
		{
			if (x == y)
			{
				return 0;
			}
			if (x <= y)
			{
				return -1;
			}
			return 1;
		}

		// Token: 0x060009A7 RID: 2471
		public abstract int Compare(TRow x, TRow y);
	}
}
