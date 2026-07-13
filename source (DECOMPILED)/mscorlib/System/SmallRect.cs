using System;

namespace System
{
	// Token: 0x02000259 RID: 601
	internal struct SmallRect
	{
		// Token: 0x06001BB1 RID: 7089 RVA: 0x00068D0E File Offset: 0x00066F0E
		public SmallRect(int left, int top, int right, int bottom)
		{
			this.Left = (short)left;
			this.Top = (short)top;
			this.Right = (short)right;
			this.Bottom = (short)bottom;
		}

		// Token: 0x04000F97 RID: 3991
		public short Left;

		// Token: 0x04000F98 RID: 3992
		public short Top;

		// Token: 0x04000F99 RID: 3993
		public short Right;

		// Token: 0x04000F9A RID: 3994
		public short Bottom;
	}
}
