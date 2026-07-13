using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003B6 RID: 950
	[Flags]
	internal enum CV_PROCFLAGS : byte
	{
		// Token: 0x04000D7F RID: 3455
		CV_PFLAG_NOFPO = 1,
		// Token: 0x04000D80 RID: 3456
		CV_PFLAG_INT = 2,
		// Token: 0x04000D81 RID: 3457
		CV_PFLAG_FAR = 4,
		// Token: 0x04000D82 RID: 3458
		CV_PFLAG_NEVER = 8,
		// Token: 0x04000D83 RID: 3459
		CV_PFLAG_NOTREACHED = 16,
		// Token: 0x04000D84 RID: 3460
		CV_PFLAG_CUST_CALL = 32,
		// Token: 0x04000D85 RID: 3461
		CV_PFLAG_NOINLINE = 64,
		// Token: 0x04000D86 RID: 3462
		CV_PFLAG_OPTDBGINFO = 128
	}
}
