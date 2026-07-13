using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003EC RID: 1004
	[Flags]
	internal enum FRAMEPROCSYM_FLAGS : uint
	{
		// Token: 0x04000E9B RID: 3739
		fHasAlloca = 1U,
		// Token: 0x04000E9C RID: 3740
		fHasSetJmp = 2U,
		// Token: 0x04000E9D RID: 3741
		fHasLongJmp = 4U,
		// Token: 0x04000E9E RID: 3742
		fHasInlAsm = 8U,
		// Token: 0x04000E9F RID: 3743
		fHasEH = 16U,
		// Token: 0x04000EA0 RID: 3744
		fInlSpec = 32U,
		// Token: 0x04000EA1 RID: 3745
		fHasSEH = 64U,
		// Token: 0x04000EA2 RID: 3746
		fNaked = 128U,
		// Token: 0x04000EA3 RID: 3747
		fSecurityChecks = 256U,
		// Token: 0x04000EA4 RID: 3748
		fAsyncEH = 512U,
		// Token: 0x04000EA5 RID: 3749
		fGSNoStackOrdering = 1024U,
		// Token: 0x04000EA6 RID: 3750
		fWasInlined = 2048U
	}
}
