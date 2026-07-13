using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003CA RID: 970
	[Flags]
	internal enum COMPILESYM_FLAGS : uint
	{
		// Token: 0x04000DD7 RID: 3543
		iLanguage = 255U,
		// Token: 0x04000DD8 RID: 3544
		fEC = 256U,
		// Token: 0x04000DD9 RID: 3545
		fNoDbgInfo = 512U,
		// Token: 0x04000DDA RID: 3546
		fLTCG = 1024U,
		// Token: 0x04000DDB RID: 3547
		fNoDataAlign = 2048U,
		// Token: 0x04000DDC RID: 3548
		fManagedPresent = 4096U,
		// Token: 0x04000DDD RID: 3549
		fSecurityChecks = 8192U,
		// Token: 0x04000DDE RID: 3550
		fHotPatch = 16384U,
		// Token: 0x04000DDF RID: 3551
		fCVTCIL = 32768U,
		// Token: 0x04000DE0 RID: 3552
		fMSILModule = 65536U
	}
}
