using System;

namespace System
{
	// Token: 0x02000258 RID: 600
	internal struct Coord
	{
		// Token: 0x06001BB0 RID: 7088 RVA: 0x00068CFC File Offset: 0x00066EFC
		public Coord(int x, int y)
		{
			this.X = (short)x;
			this.Y = (short)y;
		}

		// Token: 0x04000F95 RID: 3989
		public short X;

		// Token: 0x04000F96 RID: 3990
		public short Y;
	}
}
