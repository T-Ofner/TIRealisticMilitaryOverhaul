using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	// Token: 0x020006F4 RID: 1780
	[ComVisible(true)]
	[Flags]
	[Serializable]
	public enum StreamingContextStates
	{
		// Token: 0x04002729 RID: 10025
		CrossProcess = 1,
		// Token: 0x0400272A RID: 10026
		CrossMachine = 2,
		// Token: 0x0400272B RID: 10027
		File = 4,
		// Token: 0x0400272C RID: 10028
		Persistence = 8,
		// Token: 0x0400272D RID: 10029
		Remoting = 16,
		// Token: 0x0400272E RID: 10030
		Other = 32,
		// Token: 0x0400272F RID: 10031
		Clone = 64,
		// Token: 0x04002730 RID: 10032
		CrossAppDomain = 128,
		// Token: 0x04002731 RID: 10033
		All = 255
	}
}
