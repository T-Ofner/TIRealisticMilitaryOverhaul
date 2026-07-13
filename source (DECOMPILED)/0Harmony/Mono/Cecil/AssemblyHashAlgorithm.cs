using System;

namespace Mono.Cecil
{
	// Token: 0x020001CB RID: 459
	internal enum AssemblyHashAlgorithm : uint
	{
		// Token: 0x04000296 RID: 662
		None,
		// Token: 0x04000297 RID: 663
		MD5 = 32771U,
		// Token: 0x04000298 RID: 664
		SHA1,
		// Token: 0x04000299 RID: 665
		SHA256 = 32780U,
		// Token: 0x0400029A RID: 666
		SHA384,
		// Token: 0x0400029B RID: 667
		SHA512,
		// Token: 0x0400029C RID: 668
		Reserved = 32771U
	}
}
