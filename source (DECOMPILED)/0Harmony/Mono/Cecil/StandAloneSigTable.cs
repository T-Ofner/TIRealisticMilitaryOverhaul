using System;
using Mono.Cecil.Metadata;

namespace Mono.Cecil
{
	// Token: 0x020001E9 RID: 489
	internal sealed class StandAloneSigTable : MetadataTable<uint>
	{
		// Token: 0x060009CB RID: 2507 RVA: 0x00022170 File Offset: 0x00020370
		public override void Write(TableHeapBuffer buffer)
		{
			for (int i = 0; i < this.length; i++)
			{
				buffer.WriteBlob(this.rows[i]);
			}
		}
	}
}
