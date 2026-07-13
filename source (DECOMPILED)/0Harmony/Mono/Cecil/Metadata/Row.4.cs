using System;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002BE RID: 702
	internal struct Row<T1, T2, T3, T4, T5>
	{
		// Token: 0x060011B8 RID: 4536 RVA: 0x000381EC File Offset: 0x000363EC
		public Row(T1 col1, T2 col2, T3 col3, T4 col4, T5 col5)
		{
			this.Col1 = col1;
			this.Col2 = col2;
			this.Col3 = col3;
			this.Col4 = col4;
			this.Col5 = col5;
		}

		// Token: 0x040006B2 RID: 1714
		internal T1 Col1;

		// Token: 0x040006B3 RID: 1715
		internal T2 Col2;

		// Token: 0x040006B4 RID: 1716
		internal T3 Col3;

		// Token: 0x040006B5 RID: 1717
		internal T4 Col4;

		// Token: 0x040006B6 RID: 1718
		internal T5 Col5;
	}
}
