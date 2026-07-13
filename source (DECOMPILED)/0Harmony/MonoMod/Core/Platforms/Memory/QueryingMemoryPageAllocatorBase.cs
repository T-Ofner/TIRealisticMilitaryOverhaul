using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace MonoMod.Core.Platforms.Memory
{
	// Token: 0x0200052E RID: 1326
	internal abstract class QueryingMemoryPageAllocatorBase
	{
		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06001D3C RID: 7484
		public abstract uint PageSize { get; }

		// Token: 0x06001D3D RID: 7485
		public abstract bool TryQueryPage(IntPtr pageAddr, out bool isFree, out IntPtr allocBase, [NativeInteger] out IntPtr allocSize);

		// Token: 0x06001D3E RID: 7486
		public abstract bool TryAllocatePage([NativeInteger] IntPtr size, bool executable, out IntPtr allocated);

		// Token: 0x06001D3F RID: 7487
		public abstract bool TryAllocatePage(IntPtr pageAddr, [NativeInteger] IntPtr size, bool executable, out IntPtr allocated);

		// Token: 0x06001D40 RID: 7488
		[NullableContext(2)]
		public abstract bool TryFreePage(IntPtr pageAddr, [<1e2275ac-d19d-4a28-b6b9-9eaed3966103>NotNullWhen(false)] out string errorMsg);
	}
}
