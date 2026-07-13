using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Core.Platforms.Architectures
{
	// Token: 0x02000534 RID: 1332
	internal static class x86Shared
	{
		// Token: 0x06001D68 RID: 7528 RVA: 0x00060AC1 File Offset: 0x0005ECC1
		public static void FixSizeHint(ref int sizeHint)
		{
			if (sizeHint < 0)
			{
				sizeHint = int.MaxValue;
			}
		}

		// Token: 0x06001D69 RID: 7529 RVA: 0x00060AD0 File Offset: 0x0005ECD0
		public unsafe static bool TryRel32Detour([NativeInteger] IntPtr from, [NativeInteger] IntPtr to, int sizeHint, out NativeDetourInfo info)
		{
			IntPtr intPtr = to - (from + (IntPtr)5);
			if (sizeHint >= x86Shared.Rel32Kind.Instance.Size && (x86Shared.Is32Bit((long)intPtr) || x86Shared.Is32Bit((long)(-(long)intPtr))) && *(from + 5) != 95)
			{
				info = new NativeDetourInfo(from, to, x86Shared.Rel32Kind.Instance, null);
				return true;
			}
			info = default(NativeDetourInfo);
			return false;
		}

		// Token: 0x06001D6A RID: 7530 RVA: 0x00060B29 File Offset: 0x0005ED29
		public static bool Is32Bit(long to)
		{
			return (to & 2147483647L) == to;
		}

		// Token: 0x02000535 RID: 1333
		[NullableContext(2)]
		[Nullable(0)]
		public sealed class Rel32Kind : DetourKindBase
		{
			// Token: 0x1700067F RID: 1663
			// (get) Token: 0x06001D6B RID: 7531 RVA: 0x0003E0D3 File Offset: 0x0003C2D3
			public override int Size
			{
				get
				{
					return 5;
				}
			}

			// Token: 0x06001D6C RID: 7532 RVA: 0x00060B36 File Offset: 0x0005ED36
			public unsafe override int GetBytes(IntPtr from, IntPtr to, [Nullable(0)] global::System.Span<byte> buffer, object data, out IDisposable allocHandle)
			{
				*buffer[0] = 233;
				Unsafe.WriteUnaligned<int>(buffer[1], (int)(to - (from + (IntPtr)5)));
				allocHandle = null;
				return this.Size;
			}

			// Token: 0x06001D6D RID: 7533 RVA: 0x00060B64 File Offset: 0x0005ED64
			public override bool TryGetRetargetInfo(NativeDetourInfo orig, IntPtr to, int maxSize, out NativeDetourInfo retargetInfo)
			{
				IntPtr intPtr = to - (orig.From + (IntPtr)5);
				if (x86Shared.Is32Bit((long)intPtr) || x86Shared.Is32Bit((long)(-(long)intPtr)))
				{
					retargetInfo = new NativeDetourInfo(orig.From, to, x86Shared.Rel32Kind.Instance, null);
					return true;
				}
				retargetInfo = default(NativeDetourInfo);
				return false;
			}

			// Token: 0x06001D6E RID: 7534 RVA: 0x00060A90 File Offset: 0x0005EC90
			public override int DoRetarget(NativeDetourInfo origInfo, IntPtr to, [Nullable(0)] global::System.Span<byte> buffer, object data, out IDisposable allocationHandle, out bool needsRepatch, out bool disposeOldAlloc)
			{
				needsRepatch = true;
				disposeOldAlloc = true;
				return this.GetBytes(origInfo.From, to, buffer, data, out allocationHandle);
			}

			// Token: 0x04001214 RID: 4628
			[Nullable(1)]
			public static readonly x86Shared.Rel32Kind Instance = new x86Shared.Rel32Kind();
		}
	}
}
