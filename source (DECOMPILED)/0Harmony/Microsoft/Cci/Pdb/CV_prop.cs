using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x02000362 RID: 866
	[Flags]
	internal enum CV_prop : ushort
	{
		// Token: 0x04000C33 RID: 3123
		packed = 1,
		// Token: 0x04000C34 RID: 3124
		ctor = 2,
		// Token: 0x04000C35 RID: 3125
		ovlops = 4,
		// Token: 0x04000C36 RID: 3126
		isnested = 8,
		// Token: 0x04000C37 RID: 3127
		cnested = 16,
		// Token: 0x04000C38 RID: 3128
		opassign = 32,
		// Token: 0x04000C39 RID: 3129
		opcast = 64,
		// Token: 0x04000C3A RID: 3130
		fwdref = 128,
		// Token: 0x04000C3B RID: 3131
		scoped = 256
	}
}
