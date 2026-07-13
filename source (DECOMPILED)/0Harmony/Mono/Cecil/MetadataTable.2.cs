using System;

namespace Mono.Cecil
{
	// Token: 0x020001D9 RID: 473
	internal abstract class MetadataTable<TRow> : MetadataTable where TRow : struct
	{
		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x00021A1D File Offset: 0x0001FC1D
		public sealed override int Length
		{
			get
			{
				return this.length;
			}
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x00021A28 File Offset: 0x0001FC28
		public int AddRow(TRow row)
		{
			if (this.rows.Length == this.length)
			{
				this.Grow();
			}
			TRow[] array = this.rows;
			int num = this.length;
			this.length = num + 1;
			array[num] = row;
			return this.length;
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x00021A70 File Offset: 0x0001FC70
		private void Grow()
		{
			TRow[] array = new TRow[this.rows.Length * 2];
			Array.Copy(this.rows, array, this.rows.Length);
			this.rows = array;
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x000193CD File Offset: 0x000175CD
		public override void Sort()
		{
		}

		// Token: 0x040002B9 RID: 697
		internal TRow[] rows = new TRow[2];

		// Token: 0x040002BA RID: 698
		internal int length;
	}
}
