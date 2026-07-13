using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x0200098B RID: 2443
	[Flags]
	[Serializable]
	public enum IMPLTYPEFLAGS
	{
		// Token: 0x04002E64 RID: 11876
		IMPLTYPEFLAG_FDEFAULT = 1,
		// Token: 0x04002E65 RID: 11877
		IMPLTYPEFLAG_FSOURCE = 2,
		// Token: 0x04002E66 RID: 11878
		IMPLTYPEFLAG_FRESTRICTED = 4,
		// Token: 0x04002E67 RID: 11879
		IMPLTYPEFLAG_FDEFAULTVTABLE = 8
	}
}
