using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace MonoMod.Core.Platforms
{
	// Token: 0x020004DD RID: 1245
	[NullableContext(1)]
	internal interface IMemoryAllocator
	{
		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06001B53 RID: 6995
		int MaxSize { get; }

		// Token: 0x06001B54 RID: 6996
		bool TryAllocate(AllocationRequest request, [<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MaybeNullWhen(false)] out IAllocatedMemory allocated);

		// Token: 0x06001B55 RID: 6997
		bool TryAllocateInRange(PositionedAllocationRequest request, [<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MaybeNullWhen(false)] out IAllocatedMemory allocated);
	}
}
