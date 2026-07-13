using System;
using Mono.Cecil.Metadata;

namespace Mono.Cecil
{
	// Token: 0x020001F1 RID: 497
	internal sealed class TypeSpecTable : MetadataTable<uint>
	{
		// Token: 0x060009DC RID: 2524 RVA: 0x00022430 File Offset: 0x00020630
		public override void Write(TableHeapBuffer buffer)
		{
			for (int i = 0; i < this.length; i++)
			{
				buffer.WriteBlob(this.rows[i]);
			}
		}
	}
}
