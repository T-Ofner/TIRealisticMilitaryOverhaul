using System;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002BC RID: 700
	internal struct Row<T1, T2, T3>
	{
		// Token: 0x060011B6 RID: 4534 RVA: 0x000381B6 File Offset: 0x000363B6
		public Row(T1 col1, T2 col2, T3 col3)
		{
			this.Col1 = col1;
			this.Col2 = col2;
			this.Col3 = col3;
		}

		// Token: 0x040006AB RID: 1707
		internal T1 Col1;

		// Token: 0x040006AC RID: 1708
		internal T2 Col2;

		// Token: 0x040006AD RID: 1709
		internal T3 Col3;
	}
}
