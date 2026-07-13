using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008F9 RID: 2297
	[Flags]
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.IDLFLAG instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[Serializable]
	public enum IDLFLAG : short
	{
		// Token: 0x04002D29 RID: 11561
		IDLFLAG_NONE = 0,
		// Token: 0x04002D2A RID: 11562
		IDLFLAG_FIN = 1,
		// Token: 0x04002D2B RID: 11563
		IDLFLAG_FOUT = 2,
		// Token: 0x04002D2C RID: 11564
		IDLFLAG_FLCID = 4,
		// Token: 0x04002D2D RID: 11565
		IDLFLAG_FRETVAL = 8
	}
}
