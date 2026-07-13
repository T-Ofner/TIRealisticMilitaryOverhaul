using System;

namespace System.Runtime.ConstrainedExecution
{
	// Token: 0x0200082E RID: 2094
	[Serializable]
	public enum Consistency
	{
		// Token: 0x04002B6E RID: 11118
		MayCorruptProcess,
		// Token: 0x04002B6F RID: 11119
		MayCorruptAppDomain,
		// Token: 0x04002B70 RID: 11120
		MayCorruptInstance,
		// Token: 0x04002B71 RID: 11121
		WillNotCorruptState
	}
}
