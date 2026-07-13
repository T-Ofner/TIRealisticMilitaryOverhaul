using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000990 RID: 2448
	[Flags]
	[Serializable]
	public enum PARAMFLAG : short
	{
		// Token: 0x04002E90 RID: 11920
		PARAMFLAG_NONE = 0,
		// Token: 0x04002E91 RID: 11921
		PARAMFLAG_FIN = 1,
		// Token: 0x04002E92 RID: 11922
		PARAMFLAG_FOUT = 2,
		// Token: 0x04002E93 RID: 11923
		PARAMFLAG_FLCID = 4,
		// Token: 0x04002E94 RID: 11924
		PARAMFLAG_FRETVAL = 8,
		// Token: 0x04002E95 RID: 11925
		PARAMFLAG_FOPT = 16,
		// Token: 0x04002E96 RID: 11926
		PARAMFLAG_FHASDEFAULT = 32,
		// Token: 0x04002E97 RID: 11927
		PARAMFLAG_FHASCUSTDATA = 64
	}
}
