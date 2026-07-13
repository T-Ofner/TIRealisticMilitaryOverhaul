using System;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002BD RID: 701
	internal struct Row<T1, T2, T3, T4>
	{
		// Token: 0x060011B7 RID: 4535 RVA: 0x000381CD File Offset: 0x000363CD
		public Row(T1 col1, T2 col2, T3 col3, T4 col4)
		{
			this.Col1 = col1;
			this.Col2 = col2;
			this.Col3 = col3;
			this.Col4 = col4;
		}

		// Token: 0x040006AE RID: 1710
		internal T1 Col1;

		// Token: 0x040006AF RID: 1711
		internal T2 Col2;

		// Token: 0x040006B0 RID: 1712
		internal T3 Col3;

		// Token: 0x040006B1 RID: 1713
		internal T4 Col4;
	}
}
