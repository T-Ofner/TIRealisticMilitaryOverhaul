using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x0200099C RID: 2460
	[Serializable]
	public enum CALLCONV
	{
		// Token: 0x04002EC6 RID: 11974
		CC_CDECL = 1,
		// Token: 0x04002EC7 RID: 11975
		CC_MSCPASCAL,
		// Token: 0x04002EC8 RID: 11976
		CC_PASCAL = 2,
		// Token: 0x04002EC9 RID: 11977
		CC_MACPASCAL,
		// Token: 0x04002ECA RID: 11978
		CC_STDCALL,
		// Token: 0x04002ECB RID: 11979
		CC_RESERVED,
		// Token: 0x04002ECC RID: 11980
		CC_SYSCALL,
		// Token: 0x04002ECD RID: 11981
		CC_MPWCDECL,
		// Token: 0x04002ECE RID: 11982
		CC_MPWPASCAL,
		// Token: 0x04002ECF RID: 11983
		CC_MAX
	}
}
