using System;
using System.Runtime.CompilerServices;
using MonoMod.Core.Platforms.Architectures.AltEntryFactories;
using MonoMod.Core.Utils;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms.Architectures
{
	// Token: 0x02000532 RID: 1330
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class x86Arch : IArchitecture
	{
		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06001D53 RID: 7507 RVA: 0x0001BC03 File Offset: 0x00019E03
		public ArchitectureKind Target
		{
			get
			{
				return ArchitectureKind.x86;
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06001D54 RID: 7508 RVA: 0x0003DF65 File Offset: 0x0003C165
		public ArchitectureFeature Features
		{
			get
			{
				return ArchitectureFeature.CreateAltEntryPoint;
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06001D55 RID: 7509 RVA: 0x0006076F File Offset: 0x0005E96F
		public BytePatternCollection KnownMethodThunks
		{
			get
			{
				return Helpers.GetOrInit<BytePatternCollection>(ref this.lazyKnownMethodThunks, x86Arch.createKnownMethodThunksFunc);
			}
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06001D56 RID: 7510 RVA: 0x00060781 File Offset: 0x0005E981
		public IAltEntryFactory AltEntryFactory { get; }

		// Token: 0x06001D57 RID: 7511 RVA: 0x0006078C File Offset: 0x0005E98C
		private static BytePatternCollection CreateKnownMethodThunks()
		{
			RuntimeKind runtime = PlatformDetection.Runtime;
			bool flag = runtime - RuntimeKind.Framework <= 1;
			if (flag)
			{
				BytePattern[] array = new BytePattern[7];
				array[0] = new BytePattern(new AddressMeaning(AddressKind.Rel32, 16), new ushort[]
				{
					184, 65280, 65280, 65280, 65280, 144, 232, 65280, 65280, 65280,
					65280, 233, 65282, 65282, 65282, 65282
				});
				array[1] = new BytePattern(new AddressMeaning(AddressKind.Rel32, 5), true, new ushort[] { 233, 65282, 65282, 65282, 65282, 95 });
				array[2] = new BytePattern(new AddressMeaning(AddressKind.PrecodeFixupThunkRel32, 5), true, new ushort[] { 232, 65282, 65282, 65282, 65282, 94 });
				array[3] = new BytePattern(new AddressMeaning(AddressKind.PrecodeFixupThunkRel32, 5), true, new ushort[] { 232, 65282, 65282, 65282, 65282, 204 });
				array[4] = new BytePattern(new AddressMeaning(AddressKind.Abs32 | AddressKind.Indirect), true, new ushort[]
				{
					255, 37, 65282, 65282, 65282, 65282, 161, 65280, 65280, 65280,
					65280, 255, 37, 65280, 65280, 65280, 65280
				});
				array[5] = new BytePattern(new AddressMeaning(AddressKind.Abs32 | AddressKind.PrecodeFixupThunkRel32 | AddressKind.Indirect), true, new ushort[]
				{
					161, 65280, 65280, 65280, 65280, 255, 37, 65282, 65282, 65282,
					65282
				});
				return new BytePatternCollection(array);
			}
			return new BytePatternCollection(new BytePattern[0]);
		}

		// Token: 0x06001D58 RID: 7512 RVA: 0x00060894 File Offset: 0x0005EA94
		public NativeDetourInfo ComputeDetourInfo(IntPtr from, IntPtr to, int maxSizeHint = -1)
		{
			x86Shared.FixSizeHint(ref maxSizeHint);
			NativeDetourInfo nativeDetourInfo;
			if (x86Shared.TryRel32Detour(from, to, maxSizeHint, out nativeDetourInfo))
			{
				return nativeDetourInfo;
			}
			if (maxSizeHint < x86Arch.Abs32Kind.Instance.Size)
			{
				bool flag;
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler debugLogWarningStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler(79, 1, out flag);
				if (flag)
				{
					debugLogWarningStringHandler.AppendLiteral("Size too small for all known detour kinds; defaulting to Abs32. provided size: ");
					debugLogWarningStringHandler.AppendFormatted<int>(maxSizeHint);
				}
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Warning(ref debugLogWarningStringHandler);
			}
			return new NativeDetourInfo(from, to, x86Arch.Abs32Kind.Instance, null);
		}

		// Token: 0x06001D59 RID: 7513 RVA: 0x000608F9 File Offset: 0x0005EAF9
		[NullableContext(0)]
		public int GetDetourBytes(NativeDetourInfo info, global::System.Span<byte> buffer, [Nullable(2)] out IDisposable allocationHandle)
		{
			return DetourKindBase.GetDetourBytes(info, buffer, out allocationHandle);
		}

		// Token: 0x06001D5A RID: 7514 RVA: 0x00060904 File Offset: 0x0005EB04
		public NativeDetourInfo ComputeRetargetInfo(NativeDetourInfo detour, IntPtr to, int maxSizeHint = -1)
		{
			x86Shared.FixSizeHint(ref maxSizeHint);
			NativeDetourInfo nativeDetourInfo;
			if (DetourKindBase.TryFindRetargetInfo(detour, to, maxSizeHint, out nativeDetourInfo))
			{
				return nativeDetourInfo;
			}
			return this.ComputeDetourInfo(detour.From, to, maxSizeHint);
		}

		// Token: 0x06001D5B RID: 7515 RVA: 0x00060935 File Offset: 0x0005EB35
		[NullableContext(0)]
		public int GetRetargetBytes(NativeDetourInfo original, NativeDetourInfo retarget, global::System.Span<byte> buffer, [Nullable(2)] out IDisposable allocationHandle, out bool needsRepatch, out bool disposeOldAlloc)
		{
			return DetourKindBase.DoRetarget(original, retarget, buffer, out allocationHandle, out needsRepatch, out disposeOldAlloc);
		}

		// Token: 0x06001D5C RID: 7516 RVA: 0x00060945 File Offset: 0x0005EB45
		public x86Arch(ISystem system)
		{
			this.system = system;
			this.AltEntryFactory = new IcedAltEntryFactory(system, 32);
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06001D5D RID: 7517 RVA: 0x00060962 File Offset: 0x0005EB62
		[Nullable(0)]
		private unsafe static global::System.ReadOnlySpan<byte> WinThisVtableProxyThunk
		{
			[NullableContext(0)]
			get
			{
				return new global::System.ReadOnlySpan<byte>((void*)(&<1e2275ac-d19d-4a28-b6b9-9eaed3966103><PrivateImplementationDetails>.CC04E60244F11264BA0C35EBD477099E8E811C6267800C53D2A16574265D530A), 12);
			}
		}

		// Token: 0x06001D5E RID: 7518 RVA: 0x00060970 File Offset: 0x0005EB70
		[return: Nullable(new byte[] { 0, 1 })]
		public global::System.ReadOnlyMemory<IAllocatedMemory> CreateNativeVtableProxyStubs(IntPtr vtableBase, int vtableSize)
		{
			OSKind kernel = PlatformDetection.OS.GetKernel();
			bool flag = true;
			if (kernel.Is(OSKind.Windows))
			{
				global::System.ReadOnlySpan<byte> winThisVtableProxyThunk = x86Arch.WinThisVtableProxyThunk;
				int num = 7;
				return Shared.CreateVtableStubs(this.system, vtableBase, vtableSize, winThisVtableProxyThunk, num, flag);
			}
			throw new PlatformNotSupportedException();
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06001D5F RID: 7519 RVA: 0x000609B1 File Offset: 0x0005EBB1
		[Nullable(0)]
		private unsafe static global::System.ReadOnlySpan<byte> SpecEntryStub
		{
			[NullableContext(0)]
			get
			{
				return new global::System.ReadOnlySpan<byte>((void*)(&<1e2275ac-d19d-4a28-b6b9-9eaed3966103><PrivateImplementationDetails>.73C5DDF3D1B50EF2973C84F1EFCA106392E86FA50DDE4274E0BB239D13E1B2C4), 12);
			}
		}

		// Token: 0x06001D60 RID: 7520 RVA: 0x000609C0 File Offset: 0x0005EBC0
		public unsafe IAllocatedMemory CreateSpecialEntryStub(IntPtr target, IntPtr argument)
		{
			int length = x86Arch.SpecEntryStub.Length;
			global::System.Span<byte> span = new global::System.Span<byte>(stackalloc byte[(UIntPtr)length], length);
			x86Arch.SpecEntryStub.CopyTo(span);
			Unsafe.WriteUnaligned<IntPtr>(span[6], target);
			Unsafe.WriteUnaligned<IntPtr>(span[1], argument);
			return Shared.CreateSingleExecutableStub(this.system, span);
		}

		// Token: 0x0400120C RID: 4620
		[Nullable(2)]
		private BytePatternCollection lazyKnownMethodThunks;

		// Token: 0x0400120E RID: 4622
		private static readonly Func<BytePatternCollection> createKnownMethodThunksFunc = new Func<BytePatternCollection>(x86Arch.CreateKnownMethodThunks);

		// Token: 0x0400120F RID: 4623
		private readonly ISystem system;

		// Token: 0x04001210 RID: 4624
		private const int WinThisVtableThunkIndexOffs = 7;

		// Token: 0x04001211 RID: 4625
		private const int SpecEntryStubArgOffs = 1;

		// Token: 0x04001212 RID: 4626
		private const int SpecEntryStubTargetOffs = 6;

		// Token: 0x02000533 RID: 1331
		[NullableContext(2)]
		[Nullable(0)]
		private sealed class Abs32Kind : DetourKindBase
		{
			// Token: 0x1700067E RID: 1662
			// (get) Token: 0x06001D62 RID: 7522 RVA: 0x0003E1AB File Offset: 0x0003C3AB
			public override int Size
			{
				get
				{
					return 6;
				}
			}

			// Token: 0x06001D63 RID: 7523 RVA: 0x00060A34 File Offset: 0x0005EC34
			public unsafe override int GetBytes(IntPtr from, IntPtr to, [Nullable(0)] global::System.Span<byte> buffer, object data, out IDisposable allocHandle)
			{
				*buffer[0] = 104;
				Unsafe.WriteUnaligned<int>(buffer[1], *Unsafe.As<IntPtr, int>(ref to));
				*buffer[5] = 195;
				allocHandle = null;
				return this.Size;
			}

			// Token: 0x06001D64 RID: 7524 RVA: 0x00060A70 File Offset: 0x0005EC70
			public override bool TryGetRetargetInfo(NativeDetourInfo orig, IntPtr to, int maxSize, out NativeDetourInfo retargetInfo)
			{
				NativeDetourInfo nativeDetourInfo = orig;
				nativeDetourInfo.To = to;
				retargetInfo = nativeDetourInfo;
				return true;
			}

			// Token: 0x06001D65 RID: 7525 RVA: 0x00060A90 File Offset: 0x0005EC90
			public override int DoRetarget(NativeDetourInfo origInfo, IntPtr to, [Nullable(0)] global::System.Span<byte> buffer, object data, out IDisposable allocationHandle, out bool needsRepatch, out bool disposeOldAlloc)
			{
				needsRepatch = true;
				disposeOldAlloc = true;
				return this.GetBytes(origInfo.From, to, buffer, data, out allocationHandle);
			}

			// Token: 0x04001213 RID: 4627
			[Nullable(1)]
			public static readonly x86Arch.Abs32Kind Instance = new x86Arch.Abs32Kind();
		}
	}
}
