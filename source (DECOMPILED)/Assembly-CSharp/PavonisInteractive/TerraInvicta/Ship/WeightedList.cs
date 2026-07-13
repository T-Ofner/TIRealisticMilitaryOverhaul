using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x0200097B RID: 2427
	public class WeightedList<T>
	{
		// Token: 0x17000FC7 RID: 4039
		// (get) Token: 0x06005C39 RID: 23609 RVA: 0x002B7787 File Offset: 0x002B5987
		// (set) Token: 0x06005C3A RID: 23610 RVA: 0x002B7794 File Offset: 0x002B5994
		public int Count
		{
			get
			{
				return this.entries.Count;
			}
			private set
			{
			}
		}

		// Token: 0x06005C3B RID: 23611 RVA: 0x002B7796 File Offset: 0x002B5996
		public WeightedList()
		{
			this.entries = new List<WeightedList<T>.Entry<T>>();
			this.random = new Random();
		}

		// Token: 0x06005C3C RID: 23612 RVA: 0x002B77B4 File Offset: 0x002B59B4
		public void Add(T item, int weight)
		{
			WeightedList<T>.Entry<T> entry = new WeightedList<T>.Entry<T>(item, weight);
			this.entries.Add(entry);
			checked
			{
				this.weight += unchecked((long)weight);
			}
		}

		// Token: 0x06005C3D RID: 23613 RVA: 0x002B77E8 File Offset: 0x002B59E8
		public void Remove(T item)
		{
			foreach (WeightedList<T>.Entry<T> entry in this.entries)
			{
				T item2 = entry.item;
				if (item2.Equals(item))
				{
					this.entries.Remove(entry);
					this.weight -= (long)entry.weight;
					break;
				}
			}
		}

		// Token: 0x06005C3E RID: 23614 RVA: 0x002B7870 File Offset: 0x002B5A70
		public T Random()
		{
			double num = this.random.NextDouble() * (double)this.weight;
			foreach (WeightedList<T>.Entry<T> entry in this.entries)
			{
				if (num < (double)entry.weight)
				{
					return entry.item;
				}
			}
			return this.entries[this.random.Next(this.entries.Count)].item;
		}

		// Token: 0x04004165 RID: 16741
		private IList<WeightedList<T>.Entry<T>> entries;

		// Token: 0x04004166 RID: 16742
		private long weight;

		// Token: 0x04004167 RID: 16743
		private Random random;

		// Token: 0x02001312 RID: 4882
		private struct Entry<U>
		{
			// Token: 0x06008F52 RID: 36690 RVA: 0x0033D53B File Offset: 0x0033B73B
			public Entry(U item, int weight)
			{
				this.item = item;
				this.weight = weight;
			}

			// Token: 0x04006E2D RID: 28205
			public U item;

			// Token: 0x04006E2E RID: 28206
			public int weight;
		}
	}
}
