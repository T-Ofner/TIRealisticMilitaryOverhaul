using System;

namespace MonoMod.Utils
{
	// Token: 0x020008AA RID: 2218
	internal enum OSKind
	{
		// Token: 0x04003A8C RID: 14988
		Unknown,
		// Token: 0x04003A8D RID: 14989
		Posix,
		// Token: 0x04003A8E RID: 14990
		Linux = 9,
		// Token: 0x04003A8F RID: 14991
		Android = 41,
		// Token: 0x04003A90 RID: 14992
		OSX = 5,
		// Token: 0x04003A91 RID: 14993
		IOS = 37,
		// Token: 0x04003A92 RID: 14994
		BSD = 17,
		// Token: 0x04003A93 RID: 14995
		Windows = 2,
		// Token: 0x04003A94 RID: 14996
		Wine = 34
	}
}
