using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x0200098E RID: 2446
	[Flags]
	[Serializable]
	public enum IDLFLAG : short
	{
		// Token: 0x04002E88 RID: 11912
		IDLFLAG_NONE = 0,
		// Token: 0x04002E89 RID: 11913
		IDLFLAG_FIN = 1,
		// Token: 0x04002E8A RID: 11914
		IDLFLAG_FOUT = 2,
		// Token: 0x04002E8B RID: 11915
		IDLFLAG_FLCID = 4,
		// Token: 0x04002E8C RID: 11916
		IDLFLAG_FRETVAL = 8
	}
}
