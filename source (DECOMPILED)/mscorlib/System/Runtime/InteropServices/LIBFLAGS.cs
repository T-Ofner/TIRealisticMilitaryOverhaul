using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200091D RID: 2333
	[Obsolete]
	[Flags]
	[Serializable]
	public enum LIBFLAGS : short
	{
		// Token: 0x04002DAB RID: 11691
		LIBFLAG_FRESTRICTED = 1,
		// Token: 0x04002DAC RID: 11692
		LIBFLAG_FCONTROL = 2,
		// Token: 0x04002DAD RID: 11693
		LIBFLAG_FHIDDEN = 4,
		// Token: 0x04002DAE RID: 11694
		LIBFLAG_FHASDISKIMAGE = 8
	}
}
