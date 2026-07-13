using System;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002B5 RID: 693
	internal sealed class PdbHeapBuffer : HeapBuffer
	{
		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x060011AE RID: 4526 RVA: 0x0001908C File Offset: 0x0001728C
		public override bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x0003812B File Offset: 0x0003632B
		public PdbHeapBuffer()
			: base(0)
		{
		}
	}
}
