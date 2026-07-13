using System;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002BA RID: 698
	internal sealed class PdbHeap : Heap
	{
		// Token: 0x060011B3 RID: 4531 RVA: 0x00037813 File Offset: 0x00035A13
		public PdbHeap(byte[] data)
			: base(data)
		{
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x00038192 File Offset: 0x00036392
		public bool HasTable(Table table)
		{
			return (this.TypeSystemTables & (1L << (int)table)) != 0L;
		}

		// Token: 0x040006A5 RID: 1701
		public byte[] Id;

		// Token: 0x040006A6 RID: 1702
		public uint EntryPoint;

		// Token: 0x040006A7 RID: 1703
		public long TypeSystemTables;

		// Token: 0x040006A8 RID: 1704
		public uint[] TypeSystemTableRows;
	}
}
