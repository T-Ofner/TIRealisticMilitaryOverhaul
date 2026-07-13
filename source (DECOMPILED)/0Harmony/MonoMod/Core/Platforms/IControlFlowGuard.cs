using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Core.Platforms
{
	// Token: 0x020004DC RID: 1244
	internal interface IControlFlowGuard
	{
		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06001B50 RID: 6992
		bool IsSupported { get; }

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06001B51 RID: 6993
		int TargetAlignmentRequirement { get; }

		// Token: 0x06001B52 RID: 6994
		unsafe void RegisterValidIndirectCallTargets(void* memoryRegionStart, [NativeInteger] IntPtr memoryRegionLength, [NativeInteger] global::System.ReadOnlySpan<IntPtr> validTargetsInMemoryRegion);
	}
}
