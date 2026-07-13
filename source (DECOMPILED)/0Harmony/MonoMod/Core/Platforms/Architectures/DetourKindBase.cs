using System;
using System.Runtime.CompilerServices;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms.Architectures
{
	// Token: 0x02000530 RID: 1328
	internal abstract class DetourKindBase : INativeDetourKind
	{
		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06001D47 RID: 7495
		public abstract int Size { get; }

		// Token: 0x06001D48 RID: 7496
		[NullableContext(2)]
		public abstract int GetBytes(IntPtr from, IntPtr to, [Nullable(0)] global::System.Span<byte> buffer, object data, out IDisposable allocHandle);

		// Token: 0x06001D49 RID: 7497 RVA: 0x000602D0 File Offset: 0x0005E4D0
		public static int GetDetourBytes(NativeDetourInfo info, global::System.Span<byte> buffer, [Nullable(2)] out IDisposable allocHandle)
		{
			Helpers.ThrowIfArgumentNull<INativeDetourKind>(info.InternalKind, "info.InternalKind");
			if (buffer.Length < info.Size)
			{
				throw new ArgumentException("Buffer too short", "buffer");
			}
			return ((DetourKindBase)info.InternalKind).GetBytes(info.From, info.To, buffer, info.InternalData, out allocHandle);
		}

		// Token: 0x06001D4A RID: 7498
		public abstract bool TryGetRetargetInfo(NativeDetourInfo orig, IntPtr to, int maxSize, out NativeDetourInfo retargetInfo);

		// Token: 0x06001D4B RID: 7499 RVA: 0x00060336 File Offset: 0x0005E536
		public static bool TryFindRetargetInfo(NativeDetourInfo info, IntPtr to, int maxSize, out NativeDetourInfo retargetInfo)
		{
			Helpers.ThrowIfArgumentNull<INativeDetourKind>(info.InternalKind, "info.InternalKind");
			return ((DetourKindBase)info.InternalKind).TryGetRetargetInfo(info, to, maxSize, out retargetInfo);
		}

		// Token: 0x06001D4C RID: 7500
		[NullableContext(2)]
		public abstract int DoRetarget(NativeDetourInfo origInfo, IntPtr to, [Nullable(0)] global::System.Span<byte> buffer, object data, out IDisposable allocationHandle, out bool needsRepatch, out bool disposeOldAlloc);

		// Token: 0x06001D4D RID: 7501 RVA: 0x00060360 File Offset: 0x0005E560
		public static int DoRetarget(NativeDetourInfo orig, NativeDetourInfo info, global::System.Span<byte> buffer, [Nullable(2)] out IDisposable allocationHandle, out bool needsRepatch, out bool disposeOldAlloc)
		{
			Helpers.ThrowIfArgumentNull<INativeDetourKind>(info.InternalKind, "info.InternalKind");
			if (buffer.Length < info.Size)
			{
				throw new ArgumentException("Buffer too short", "buffer");
			}
			return ((DetourKindBase)info.InternalKind).DoRetarget(orig, info.To, buffer, info.InternalData, out allocationHandle, out needsRepatch, out disposeOldAlloc);
		}
	}
}
