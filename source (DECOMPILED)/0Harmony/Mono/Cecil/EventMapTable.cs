using System;
using Mono.Cecil.Metadata;

namespace Mono.Cecil
{
	// Token: 0x020001EA RID: 490
	internal sealed class EventMapTable : MetadataTable<Row<uint, uint>>
	{
		// Token: 0x060009CD RID: 2509 RVA: 0x000221A4 File Offset: 0x000203A4
		public override void Write(TableHeapBuffer buffer)
		{
			for (int i = 0; i < this.length; i++)
			{
				buffer.WriteRID(this.rows[i].Col1, Table.TypeDef);
				buffer.WriteRID(this.rows[i].Col2, Table.Event);
			}
		}
	}
}
