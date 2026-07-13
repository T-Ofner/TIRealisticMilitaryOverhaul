using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000906 RID: 2310
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.CALLCONV instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[Serializable]
	public enum CALLCONV
	{
		// Token: 0x04002D60 RID: 11616
		CC_CDECL = 1,
		// Token: 0x04002D61 RID: 11617
		CC_MSCPASCAL,
		// Token: 0x04002D62 RID: 11618
		CC_PASCAL = 2,
		// Token: 0x04002D63 RID: 11619
		CC_MACPASCAL,
		// Token: 0x04002D64 RID: 11620
		CC_STDCALL,
		// Token: 0x04002D65 RID: 11621
		CC_RESERVED,
		// Token: 0x04002D66 RID: 11622
		CC_SYSCALL,
		// Token: 0x04002D67 RID: 11623
		CC_MPWCDECL,
		// Token: 0x04002D68 RID: 11624
		CC_MPWPASCAL,
		// Token: 0x04002D69 RID: 11625
		CC_MAX
	}
}
