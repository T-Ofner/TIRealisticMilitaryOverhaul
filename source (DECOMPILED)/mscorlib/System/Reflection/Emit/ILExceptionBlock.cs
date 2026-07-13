using System;

namespace System.Reflection.Emit
{
	// Token: 0x0200035E RID: 862
	internal struct ILExceptionBlock
	{
		// Token: 0x060026EB RID: 9963 RVA: 0x00002194 File Offset: 0x00000394
		internal void Debug()
		{
		}

		// Token: 0x0400142D RID: 5165
		public const int CATCH = 0;

		// Token: 0x0400142E RID: 5166
		public const int FILTER = 1;

		// Token: 0x0400142F RID: 5167
		public const int FINALLY = 2;

		// Token: 0x04001430 RID: 5168
		public const int FAULT = 4;

		// Token: 0x04001431 RID: 5169
		public const int FILTER_START = -1;

		// Token: 0x04001432 RID: 5170
		internal Type extype;

		// Token: 0x04001433 RID: 5171
		internal int type;

		// Token: 0x04001434 RID: 5172
		internal int start;

		// Token: 0x04001435 RID: 5173
		internal int len;

		// Token: 0x04001436 RID: 5174
		internal int filter_offset;
	}
}
