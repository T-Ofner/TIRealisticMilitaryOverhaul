using System;
using Mono.Cecil.Metadata;

namespace Mono.Cecil
{
	// Token: 0x020001DB RID: 475
	internal sealed class ModuleTable : OneRowTable<Row<uint, uint>>
	{
		// Token: 0x060009A9 RID: 2473 RVA: 0x00021AE8 File Offset: 0x0001FCE8
		public override void Write(TableHeapBuffer buffer)
		{
			buffer.WriteUInt16(0);
			buffer.WriteString(this.row.Col1);
			buffer.WriteGuid(this.row.Col2);
			buffer.WriteUInt16(0);
			buffer.WriteUInt16(0);
		}
	}
}
