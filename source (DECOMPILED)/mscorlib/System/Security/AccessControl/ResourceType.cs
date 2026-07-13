using System;

namespace System.Security.AccessControl
{
	// Token: 0x0200060F RID: 1551
	public enum ResourceType
	{
		// Token: 0x04002204 RID: 8708
		Unknown,
		// Token: 0x04002205 RID: 8709
		FileObject,
		// Token: 0x04002206 RID: 8710
		Service,
		// Token: 0x04002207 RID: 8711
		Printer,
		// Token: 0x04002208 RID: 8712
		RegistryKey,
		// Token: 0x04002209 RID: 8713
		LMShare,
		// Token: 0x0400220A RID: 8714
		KernelObject,
		// Token: 0x0400220B RID: 8715
		WindowObject,
		// Token: 0x0400220C RID: 8716
		DSObject,
		// Token: 0x0400220D RID: 8717
		DSObjectAll,
		// Token: 0x0400220E RID: 8718
		ProviderDefined,
		// Token: 0x0400220F RID: 8719
		WmiGuidObject,
		// Token: 0x04002210 RID: 8720
		RegistryWow6432Key
	}
}
