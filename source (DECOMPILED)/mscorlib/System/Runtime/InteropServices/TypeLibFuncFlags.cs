using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008B8 RID: 2232
	[ComVisible(true)]
	[Flags]
	[Serializable]
	public enum TypeLibFuncFlags
	{
		// Token: 0x04002C20 RID: 11296
		FRestricted = 1,
		// Token: 0x04002C21 RID: 11297
		FSource = 2,
		// Token: 0x04002C22 RID: 11298
		FBindable = 4,
		// Token: 0x04002C23 RID: 11299
		FRequestEdit = 8,
		// Token: 0x04002C24 RID: 11300
		FDisplayBind = 16,
		// Token: 0x04002C25 RID: 11301
		FDefaultBind = 32,
		// Token: 0x04002C26 RID: 11302
		FHidden = 64,
		// Token: 0x04002C27 RID: 11303
		FUsesGetLastError = 128,
		// Token: 0x04002C28 RID: 11304
		FDefaultCollelem = 256,
		// Token: 0x04002C29 RID: 11305
		FUiDefault = 512,
		// Token: 0x04002C2A RID: 11306
		FNonBrowsable = 1024,
		// Token: 0x04002C2B RID: 11307
		FReplaceable = 2048,
		// Token: 0x04002C2C RID: 11308
		FImmediateBind = 4096
	}
}
