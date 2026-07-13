using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003C8 RID: 968
	[Flags]
	internal enum CFLAGSYM_FLAGS : ushort
	{
		// Token: 0x04000DCC RID: 3532
		pcode = 1,
		// Token: 0x04000DCD RID: 3533
		floatprec = 6,
		// Token: 0x04000DCE RID: 3534
		floatpkg = 24,
		// Token: 0x04000DCF RID: 3535
		ambdata = 224,
		// Token: 0x04000DD0 RID: 3536
		ambcode = 1792,
		// Token: 0x04000DD1 RID: 3537
		mode32 = 2048
	}
}
