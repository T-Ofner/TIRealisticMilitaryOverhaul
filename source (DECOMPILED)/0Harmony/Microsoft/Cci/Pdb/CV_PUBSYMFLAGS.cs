using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003D6 RID: 982
	[Flags]
	internal enum CV_PUBSYMFLAGS : uint
	{
		// Token: 0x04000E0B RID: 3595
		fNone = 0U,
		// Token: 0x04000E0C RID: 3596
		fCode = 1U,
		// Token: 0x04000E0D RID: 3597
		fFunction = 2U,
		// Token: 0x04000E0E RID: 3598
		fManaged = 4U,
		// Token: 0x04000E0F RID: 3599
		fMSIL = 8U
	}
}
