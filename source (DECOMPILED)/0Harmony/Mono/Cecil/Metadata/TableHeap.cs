using System;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002C5 RID: 709
	internal sealed class TableHeap : Heap
	{
		// Token: 0x170004AF RID: 1199
		public TableInformation this[Table table]
		{
			get
			{
				return this.Tables[(int)table];
			}
		}

		// Token: 0x060011C7 RID: 4551 RVA: 0x0003842E File Offset: 0x0003662E
		public TableHeap(byte[] data)
			: base(data)
		{
		}

		// Token: 0x060011C8 RID: 4552 RVA: 0x00038444 File Offset: 0x00036644
		public bool HasTable(Table table)
		{
			return (this.Valid & (1L << (int)table)) != 0L;
		}

		// Token: 0x04000700 RID: 1792
		public long Valid;

		// Token: 0x04000701 RID: 1793
		public long Sorted;

		// Token: 0x04000702 RID: 1794
		public readonly TableInformation[] Tables = new TableInformation[58];
	}
}
