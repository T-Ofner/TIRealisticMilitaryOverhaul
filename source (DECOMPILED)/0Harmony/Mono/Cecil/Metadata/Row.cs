using System;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002BB RID: 699
	internal struct Row<T1, T2>
	{
		// Token: 0x060011B5 RID: 4533 RVA: 0x000381A6 File Offset: 0x000363A6
		public Row(T1 col1, T2 col2)
		{
			this.Col1 = col1;
			this.Col2 = col2;
		}

		// Token: 0x040006A9 RID: 1705
		internal T1 Col1;

		// Token: 0x040006AA RID: 1706
		internal T2 Col2;
	}
}
