using System;
using Mono.Cecil.Metadata;

namespace Mono.Cecil
{
	// Token: 0x020001F9 RID: 505
	internal sealed class NestedClassTable : SortedTable<Row<uint, uint>>
	{
		// Token: 0x060009EE RID: 2542 RVA: 0x0002288C File Offset: 0x00020A8C
		public override void Write(TableHeapBuffer buffer)
		{
			for (int i = 0; i < this.length; i++)
			{
				buffer.WriteRID(this.rows[i].Col1, Table.TypeDef);
				buffer.WriteRID(this.rows[i].Col2, Table.TypeDef);
			}
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x00021FF5 File Offset: 0x000201F5
		public override int Compare(Row<uint, uint> x, Row<uint, uint> y)
		{
			return SortedTable<Row<uint, uint>>.Compare(x.Col1, y.Col1);
		}
	}
}
