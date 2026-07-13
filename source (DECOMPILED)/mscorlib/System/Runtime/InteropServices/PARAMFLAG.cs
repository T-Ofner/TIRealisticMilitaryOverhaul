using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008FB RID: 2299
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.PARAMFLAG instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[Flags]
	[Serializable]
	public enum PARAMFLAG : short
	{
		// Token: 0x04002D31 RID: 11569
		PARAMFLAG_NONE = 0,
		// Token: 0x04002D32 RID: 11570
		PARAMFLAG_FIN = 1,
		// Token: 0x04002D33 RID: 11571
		PARAMFLAG_FOUT = 2,
		// Token: 0x04002D34 RID: 11572
		PARAMFLAG_FLCID = 4,
		// Token: 0x04002D35 RID: 11573
		PARAMFLAG_FRETVAL = 8,
		// Token: 0x04002D36 RID: 11574
		PARAMFLAG_FOPT = 16,
		// Token: 0x04002D37 RID: 11575
		PARAMFLAG_FHASDEFAULT = 32,
		// Token: 0x04002D38 RID: 11576
		PARAMFLAG_FHASCUSTDATA = 64
	}
}
