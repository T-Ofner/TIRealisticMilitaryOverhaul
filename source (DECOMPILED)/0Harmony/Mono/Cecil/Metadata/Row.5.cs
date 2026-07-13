using System;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002BF RID: 703
	internal struct Row<T1, T2, T3, T4, T5, T6>
	{
		// Token: 0x060011B9 RID: 4537 RVA: 0x00038213 File Offset: 0x00036413
		public Row(T1 col1, T2 col2, T3 col3, T4 col4, T5 col5, T6 col6)
		{
			this.Col1 = col1;
			this.Col2 = col2;
			this.Col3 = col3;
			this.Col4 = col4;
			this.Col5 = col5;
			this.Col6 = col6;
		}

		// Token: 0x040006B7 RID: 1719
		internal T1 Col1;

		// Token: 0x040006B8 RID: 1720
		internal T2 Col2;

		// Token: 0x040006B9 RID: 1721
		internal T3 Col3;

		// Token: 0x040006BA RID: 1722
		internal T4 Col4;

		// Token: 0x040006BB RID: 1723
		internal T5 Col5;

		// Token: 0x040006BC RID: 1724
		internal T6 Col6;
	}
}
