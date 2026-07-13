using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms
{
	// Token: 0x020004E5 RID: 1253
	[NullableContext(1)]
	internal interface ISystem
	{
		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06001B91 RID: 7057
		OSKind Target { get; }

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06001B92 RID: 7058
		SystemFeature Features { get; }

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06001B93 RID: 7059
		Abi? DefaultAbi { get; }

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06001B94 RID: 7060
		IMemoryAllocator MemoryAllocator { get; }

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06001B95 RID: 7061
		[Nullable(2)]
		INativeExceptionHelper NativeExceptionHelper
		{
			[NullableContext(2)]
			get;
		}

		// Token: 0x06001B96 RID: 7062
		[return: Nullable(new byte[] { 1, 2 })]
		IEnumerable<string> EnumerateLoadedModuleFiles();

		// Token: 0x06001B97 RID: 7063
		[return: NativeInteger]
		IntPtr GetSizeOfReadableMemory(IntPtr start, [NativeInteger] IntPtr guess);

		// Token: 0x06001B98 RID: 7064
		[NullableContext(0)]
		void PatchData(PatchTargetKind targetKind, IntPtr patchTarget, global::System.ReadOnlySpan<byte> data, global::System.Span<byte> backup);
	}
}
