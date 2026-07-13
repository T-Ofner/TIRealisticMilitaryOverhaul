using System;

namespace UnityEngine.Profiling.Memory.Experimental
{
	// Token: 0x02000258 RID: 600
	[Flags]
	public enum CaptureFlags : uint
	{
		// Token: 0x0400086C RID: 2156
		ManagedObjects = 1U,
		// Token: 0x0400086D RID: 2157
		NativeObjects = 2U,
		// Token: 0x0400086E RID: 2158
		NativeAllocations = 4U,
		// Token: 0x0400086F RID: 2159
		NativeAllocationSites = 8U,
		// Token: 0x04000870 RID: 2160
		NativeStackTraces = 16U
	}
}
