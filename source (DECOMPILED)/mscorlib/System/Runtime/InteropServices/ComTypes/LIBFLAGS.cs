using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x020009A2 RID: 2466
	[Flags]
	[Serializable]
	public enum LIBFLAGS : short
	{
		// Token: 0x04002EF2 RID: 12018
		LIBFLAG_FRESTRICTED = 1,
		// Token: 0x04002EF3 RID: 12019
		LIBFLAG_FCONTROL = 2,
		// Token: 0x04002EF4 RID: 12020
		LIBFLAG_FHIDDEN = 4,
		// Token: 0x04002EF5 RID: 12021
		LIBFLAG_FHASDISKIMAGE = 8
	}
}
