using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008B7 RID: 2231
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum TypeLibTypeFlags
	{
		// Token: 0x04002C11 RID: 11281
		FAppObject = 1,
		// Token: 0x04002C12 RID: 11282
		FCanCreate = 2,
		// Token: 0x04002C13 RID: 11283
		FLicensed = 4,
		// Token: 0x04002C14 RID: 11284
		FPreDeclId = 8,
		// Token: 0x04002C15 RID: 11285
		FHidden = 16,
		// Token: 0x04002C16 RID: 11286
		FControl = 32,
		// Token: 0x04002C17 RID: 11287
		FDual = 64,
		// Token: 0x04002C18 RID: 11288
		FNonExtensible = 128,
		// Token: 0x04002C19 RID: 11289
		FOleAutomation = 256,
		// Token: 0x04002C1A RID: 11290
		FRestricted = 512,
		// Token: 0x04002C1B RID: 11291
		FAggregatable = 1024,
		// Token: 0x04002C1C RID: 11292
		FReplaceable = 2048,
		// Token: 0x04002C1D RID: 11293
		FDispatchable = 4096,
		// Token: 0x04002C1E RID: 11294
		FReverseBind = 8192
	}
}
