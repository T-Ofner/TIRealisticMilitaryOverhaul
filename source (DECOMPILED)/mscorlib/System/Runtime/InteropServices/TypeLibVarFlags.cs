using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008B9 RID: 2233
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum TypeLibVarFlags
	{
		// Token: 0x04002C2E RID: 11310
		FReadOnly = 1,
		// Token: 0x04002C2F RID: 11311
		FSource = 2,
		// Token: 0x04002C30 RID: 11312
		FBindable = 4,
		// Token: 0x04002C31 RID: 11313
		FRequestEdit = 8,
		// Token: 0x04002C32 RID: 11314
		FDisplayBind = 16,
		// Token: 0x04002C33 RID: 11315
		FDefaultBind = 32,
		// Token: 0x04002C34 RID: 11316
		FHidden = 64,
		// Token: 0x04002C35 RID: 11317
		FRestricted = 128,
		// Token: 0x04002C36 RID: 11318
		FDefaultCollelem = 256,
		// Token: 0x04002C37 RID: 11319
		FUiDefault = 512,
		// Token: 0x04002C38 RID: 11320
		FNonBrowsable = 1024,
		// Token: 0x04002C39 RID: 11321
		FReplaceable = 2048,
		// Token: 0x04002C3A RID: 11322
		FImmediateBind = 4096
	}
}
