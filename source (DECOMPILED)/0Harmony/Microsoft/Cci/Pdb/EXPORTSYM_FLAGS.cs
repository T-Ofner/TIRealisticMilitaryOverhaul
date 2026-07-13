using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003F5 RID: 1013
	[Flags]
	internal enum EXPORTSYM_FLAGS : ushort
	{
		// Token: 0x04000ED4 RID: 3796
		fConstant = 1,
		// Token: 0x04000ED5 RID: 3797
		fData = 2,
		// Token: 0x04000ED6 RID: 3798
		fPrivate = 4,
		// Token: 0x04000ED7 RID: 3799
		fNoName = 8,
		// Token: 0x04000ED8 RID: 3800
		fOrdinal = 16,
		// Token: 0x04000ED9 RID: 3801
		fForwarder = 32
	}
}
