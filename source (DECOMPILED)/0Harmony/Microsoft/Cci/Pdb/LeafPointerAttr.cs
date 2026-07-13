using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x0200036B RID: 875
	[Flags]
	internal enum LeafPointerAttr : uint
	{
		// Token: 0x04000C53 RID: 3155
		ptrtype = 31U,
		// Token: 0x04000C54 RID: 3156
		ptrmode = 224U,
		// Token: 0x04000C55 RID: 3157
		isflat32 = 256U,
		// Token: 0x04000C56 RID: 3158
		isvolatile = 512U,
		// Token: 0x04000C57 RID: 3159
		isconst = 1024U,
		// Token: 0x04000C58 RID: 3160
		isunaligned = 2048U,
		// Token: 0x04000C59 RID: 3161
		isrestrict = 4096U
	}
}
