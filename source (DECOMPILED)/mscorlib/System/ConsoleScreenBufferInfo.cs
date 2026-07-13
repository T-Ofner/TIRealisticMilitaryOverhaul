using System;

namespace System
{
	// Token: 0x0200025A RID: 602
	internal struct ConsoleScreenBufferInfo
	{
		// Token: 0x04000F9B RID: 3995
		public Coord Size;

		// Token: 0x04000F9C RID: 3996
		public Coord CursorPosition;

		// Token: 0x04000F9D RID: 3997
		public short Attribute;

		// Token: 0x04000F9E RID: 3998
		public SmallRect Window;

		// Token: 0x04000F9F RID: 3999
		public Coord MaxWindowSize;
	}
}
