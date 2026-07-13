using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008D6 RID: 2262
	[ComVisible(true)]
	[Serializable]
	public enum CallingConvention
	{
		// Token: 0x04002CBF RID: 11455
		Winapi = 1,
		// Token: 0x04002CC0 RID: 11456
		Cdecl,
		// Token: 0x04002CC1 RID: 11457
		StdCall,
		// Token: 0x04002CC2 RID: 11458
		ThisCall,
		// Token: 0x04002CC3 RID: 11459
		FastCall
	}
}
