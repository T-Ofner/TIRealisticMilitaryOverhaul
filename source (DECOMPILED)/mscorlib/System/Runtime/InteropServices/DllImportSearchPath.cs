using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008C5 RID: 2245
	[Flags]
	public enum DllImportSearchPath
	{
		// Token: 0x04002C94 RID: 11412
		UseDllDirectoryForDependencies = 256,
		// Token: 0x04002C95 RID: 11413
		ApplicationDirectory = 512,
		// Token: 0x04002C96 RID: 11414
		UserDirectories = 1024,
		// Token: 0x04002C97 RID: 11415
		System32 = 2048,
		// Token: 0x04002C98 RID: 11416
		SafeDirectories = 4096,
		// Token: 0x04002C99 RID: 11417
		AssemblyDirectory = 2,
		// Token: 0x04002C9A RID: 11418
		LegacyBehavior = 0
	}
}
