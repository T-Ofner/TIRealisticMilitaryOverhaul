using System;

namespace TMPro
{
	// Token: 0x0200006B RID: 107
	public struct CaretInfo
	{
		// Token: 0x06000554 RID: 1364 RVA: 0x00023ECC File Offset: 0x000220CC
		public CaretInfo(int index, CaretPosition position)
		{
			this.index = index;
			this.position = position;
		}

		// Token: 0x040004D1 RID: 1233
		public int index;

		// Token: 0x040004D2 RID: 1234
		public CaretPosition position;
	}
}
