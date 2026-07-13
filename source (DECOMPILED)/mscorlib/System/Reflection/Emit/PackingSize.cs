using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000375 RID: 885
	[ComVisible(true)]
	[Serializable]
	public enum PackingSize
	{
		// Token: 0x040015B0 RID: 5552
		Unspecified,
		// Token: 0x040015B1 RID: 5553
		Size1,
		// Token: 0x040015B2 RID: 5554
		Size2,
		// Token: 0x040015B3 RID: 5555
		Size4 = 4,
		// Token: 0x040015B4 RID: 5556
		Size8 = 8,
		// Token: 0x040015B5 RID: 5557
		Size16 = 16,
		// Token: 0x040015B6 RID: 5558
		Size32 = 32,
		// Token: 0x040015B7 RID: 5559
		Size64 = 64,
		// Token: 0x040015B8 RID: 5560
		Size128 = 128
	}
}
