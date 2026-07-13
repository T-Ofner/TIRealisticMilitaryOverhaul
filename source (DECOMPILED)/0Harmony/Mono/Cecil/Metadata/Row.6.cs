using System;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002C0 RID: 704
	internal struct Row<T1, T2, T3, T4, T5, T6, T7, T8, T9>
	{
		// Token: 0x060011BA RID: 4538 RVA: 0x00038244 File Offset: 0x00036444
		public Row(T1 col1, T2 col2, T3 col3, T4 col4, T5 col5, T6 col6, T7 col7, T8 col8, T9 col9)
		{
			this.Col1 = col1;
			this.Col2 = col2;
			this.Col3 = col3;
			this.Col4 = col4;
			this.Col5 = col5;
			this.Col6 = col6;
			this.Col7 = col7;
			this.Col8 = col8;
			this.Col9 = col9;
		}

		// Token: 0x040006BD RID: 1725
		internal T1 Col1;

		// Token: 0x040006BE RID: 1726
		internal T2 Col2;

		// Token: 0x040006BF RID: 1727
		internal T3 Col3;

		// Token: 0x040006C0 RID: 1728
		internal T4 Col4;

		// Token: 0x040006C1 RID: 1729
		internal T5 Col5;

		// Token: 0x040006C2 RID: 1730
		internal T6 Col6;

		// Token: 0x040006C3 RID: 1731
		internal T7 Col7;

		// Token: 0x040006C4 RID: 1732
		internal T8 Col8;

		// Token: 0x040006C5 RID: 1733
		internal T9 Col9;
	}
}
