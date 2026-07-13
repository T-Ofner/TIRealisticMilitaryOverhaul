using System;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002B9 RID: 697
	internal abstract class Heap
	{
		// Token: 0x060011B2 RID: 4530 RVA: 0x00038183 File Offset: 0x00036383
		protected Heap(byte[] data)
		{
			this.data = data;
		}

		// Token: 0x040006A3 RID: 1699
		public int IndexSize;

		// Token: 0x040006A4 RID: 1700
		internal readonly byte[] data;
	}
}
