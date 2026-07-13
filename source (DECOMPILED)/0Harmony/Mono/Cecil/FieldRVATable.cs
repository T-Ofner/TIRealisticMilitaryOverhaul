using System;
using Mono.Cecil.Metadata;

namespace Mono.Cecil
{
	// Token: 0x020001F3 RID: 499
	internal sealed class FieldRVATable : SortedTable<Row<uint, uint>>
	{
		// Token: 0x060009E1 RID: 2529 RVA: 0x000224F4 File Offset: 0x000206F4
		public override void Write(TableHeapBuffer buffer)
		{
			this.position = buffer.position;
			for (int i = 0; i < this.length; i++)
			{
				buffer.WriteUInt32(this.rows[i].Col1);
				buffer.WriteRID(this.rows[i].Col2, Table.Field);
			}
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x0002215D File Offset: 0x0002035D
		public override int Compare(Row<uint, uint> x, Row<uint, uint> y)
		{
			return SortedTable<Row<uint, uint>>.Compare(x.Col2, y.Col2);
		}

		// Token: 0x040002BB RID: 699
		internal int position;
	}
}
