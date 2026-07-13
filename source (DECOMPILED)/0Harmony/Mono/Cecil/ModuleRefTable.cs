using System;
using Mono.Cecil.Metadata;

namespace Mono.Cecil
{
	// Token: 0x020001F0 RID: 496
	internal sealed class ModuleRefTable : MetadataTable<uint>
	{
		// Token: 0x060009DA RID: 2522 RVA: 0x00022404 File Offset: 0x00020604
		public override void Write(TableHeapBuffer buffer)
		{
			for (int i = 0; i < this.length; i++)
			{
				buffer.WriteString(this.rows[i]);
			}
		}
	}
}
