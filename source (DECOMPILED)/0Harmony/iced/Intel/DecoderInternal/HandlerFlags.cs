using System;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000673 RID: 1651
	[Flags]
	internal enum HandlerFlags : uint
	{
		// Token: 0x040034B4 RID: 13492
		None = 0U,
		// Token: 0x040034B5 RID: 13493
		Xacquire = 1U,
		// Token: 0x040034B6 RID: 13494
		Xrelease = 2U,
		// Token: 0x040034B7 RID: 13495
		XacquireXreleaseNoLock = 4U,
		// Token: 0x040034B8 RID: 13496
		Lock = 8U
	}
}
