using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008F6 RID: 2294
	[Flags]
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.IMPLTYPEFLAGS instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[Serializable]
	public enum IMPLTYPEFLAGS
	{
		// Token: 0x04002D05 RID: 11525
		IMPLTYPEFLAG_FDEFAULT = 1,
		// Token: 0x04002D06 RID: 11526
		IMPLTYPEFLAG_FSOURCE = 2,
		// Token: 0x04002D07 RID: 11527
		IMPLTYPEFLAG_FRESTRICTED = 4,
		// Token: 0x04002D08 RID: 11528
		IMPLTYPEFLAG_FDEFAULTVTABLE = 8
	}
}
