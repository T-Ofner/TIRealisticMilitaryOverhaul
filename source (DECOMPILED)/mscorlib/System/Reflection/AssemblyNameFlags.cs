using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002D4 RID: 724
	[ComVisible(true)]
	[Flags]
	[Serializable]
	public enum AssemblyNameFlags
	{
		// Token: 0x0400117A RID: 4474
		None = 0,
		// Token: 0x0400117B RID: 4475
		PublicKey = 1,
		// Token: 0x0400117C RID: 4476
		EnableJITcompileOptimizer = 16384,
		// Token: 0x0400117D RID: 4477
		EnableJITcompileTracking = 32768,
		// Token: 0x0400117E RID: 4478
		Retargetable = 256
	}
}
