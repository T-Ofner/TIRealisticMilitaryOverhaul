using System;

namespace Mono.Cecil
{
	// Token: 0x020001CA RID: 458
	[Flags]
	internal enum AssemblyAttributes : uint
	{
		// Token: 0x0400028F RID: 655
		PublicKey = 1U,
		// Token: 0x04000290 RID: 656
		SideBySideCompatible = 0U,
		// Token: 0x04000291 RID: 657
		Retargetable = 256U,
		// Token: 0x04000292 RID: 658
		WindowsRuntime = 512U,
		// Token: 0x04000293 RID: 659
		DisableJITCompileOptimizer = 16384U,
		// Token: 0x04000294 RID: 660
		EnableJITCompileTracking = 32768U
	}
}
