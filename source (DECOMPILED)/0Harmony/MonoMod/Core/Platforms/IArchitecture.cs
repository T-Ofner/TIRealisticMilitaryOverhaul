using System;
using System.Runtime.CompilerServices;
using MonoMod.Core.Utils;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms
{
	// Token: 0x020004D9 RID: 1241
	[NullableContext(1)]
	internal interface IArchitecture
	{
		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06001B33 RID: 6963
		ArchitectureKind Target { get; }

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001B34 RID: 6964
		ArchitectureFeature Features { get; }

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001B35 RID: 6965
		BytePatternCollection KnownMethodThunks { get; }

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001B36 RID: 6966
		IAltEntryFactory AltEntryFactory { get; }

		// Token: 0x06001B37 RID: 6967
		NativeDetourInfo ComputeDetourInfo(IntPtr from, IntPtr target, int maxSizeHint = -1);

		// Token: 0x06001B38 RID: 6968
		[NullableContext(0)]
		int GetDetourBytes(NativeDetourInfo info, global::System.Span<byte> buffer, [Nullable(2)] out IDisposable allocationHandle);

		// Token: 0x06001B39 RID: 6969
		NativeDetourInfo ComputeRetargetInfo(NativeDetourInfo detour, IntPtr target, int maxSizeHint = -1);

		// Token: 0x06001B3A RID: 6970
		[NullableContext(0)]
		int GetRetargetBytes(NativeDetourInfo original, NativeDetourInfo retarget, global::System.Span<byte> buffer, [Nullable(2)] out IDisposable allocationHandle, out bool needsRepatch, out bool disposeOldAlloc);

		// Token: 0x06001B3B RID: 6971
		[return: Nullable(new byte[] { 0, 1 })]
		global::System.ReadOnlyMemory<IAllocatedMemory> CreateNativeVtableProxyStubs(IntPtr vtableBase, int vtableSize);

		// Token: 0x06001B3C RID: 6972
		IAllocatedMemory CreateSpecialEntryStub(IntPtr target, IntPtr argument);
	}
}
