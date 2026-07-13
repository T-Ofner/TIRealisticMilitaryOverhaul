using System;
using System.Runtime.CompilerServices;
using MonoMod.Core.Platforms.Architectures.AltEntryFactories;
using MonoMod.Core.Utils;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms.Architectures
{
	// Token: 0x02000536 RID: 1334
	internal sealed class x86_64Arch : IArchitecture
	{
		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06001D71 RID: 7537 RVA: 0x0005A4BF File Offset: 0x000586BF
		public ArchitectureKind Target
		{
			get
			{
				return ArchitectureKind.x86_64;
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06001D72 RID: 7538 RVA: 0x0003E1AB File Offset: 0x0003C3AB
		public ArchitectureFeature Features
		{
			get
			{
				return ArchitectureFeature.Immediate64 | ArchitectureFeature.CreateAltEntryPoint;
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x06001D73 RID: 7539 RVA: 0x00060BC2 File Offset: 0x0005EDC2
		[Nullable(1)]
		public BytePatternCollection KnownMethodThunks
		{
			[NullableContext(1)]
			get
			{
				return Helpers.GetOrInit<BytePatternCollection>(ref this.lazyKnownMethodThunks, x86_64Arch.createKnownMethodThunksFunc);
			}
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x06001D74 RID: 7540 RVA: 0x00060BD4 File Offset: 0x0005EDD4
		[Nullable(1)]
		public IAltEntryFactory AltEntryFactory
		{
			[NullableContext(1)]
			get;
		}

		// Token: 0x06001D75 RID: 7541 RVA: 0x00060BDC File Offset: 0x0005EDDC
		[NullableContext(1)]
		private static BytePatternCollection CreateKnownMethodThunks()
		{
			RuntimeKind runtime = PlatformDetection.Runtime;
			bool flag = runtime - RuntimeKind.Framework <= 1;
			if (flag)
			{
				BytePattern[] array = new BytePattern[14];
				array[0] = new BytePattern(new AddressMeaning(AddressKind.Abs64), true, new ushort[]
				{
					72, 133, 201, 116, 65280, 72, 139, 1, 73, 65280,
					65280, 65280, 65280, 65280, 65280, 65280, 65280, 65280, 73, 59,
					194, 116, 65280, 72, 184, 65282, 65282, 65282, 65282, 65282,
					65282, 65282, 65282
				});
				array[1] = new BytePattern(new AddressMeaning(AddressKind.Rel32, 5), true, new ushort[] { 233, 65282, 65282, 65282, 65282, 95 });
				array[2] = new BytePattern(new AddressMeaning(AddressKind.Abs64), false, new ushort[]
				{
					72, 184, 65282, 65282, 65282, 65282, 65282, 65282, 65282, 65282,
					255, 224
				});
				array[3] = new BytePattern(new AddressMeaning(AddressKind.Rel32, 19), false, new byte[]
				{
					240, byte.MaxValue, 0, 0, 0, 0, 0, 0, 0, 0,
					byte.MaxValue, byte.MaxValue, 240, byte.MaxValue, byte.MaxValue, 0, 0, 0, 0
				}, new byte[]
				{
					64, 184, 0, 0, 0, 0, 0, 0, 0, 0,
					102, byte.MaxValue, 0, 15, 133, 2, 2, 2, 2
				});
				array[4] = new BytePattern(new AddressMeaning(AddressKind.Abs64), false, new byte[]
				{
					240, byte.MaxValue, 0, 0, 0, 0, 0, 0, 0, 0,
					byte.MaxValue, byte.MaxValue, 240, byte.MaxValue, 0, byte.MaxValue, byte.MaxValue, 0, 0, 0,
					0, 0, 0, 0, 0, byte.MaxValue, byte.MaxValue
				}, new byte[]
				{
					64, 184, 0, 0, 0, 0, 0, 0, 0, 0,
					102, byte.MaxValue, 0, 116, 0, 72, 184, 2, 2, 2,
					2, 2, 2, 2, 2, byte.MaxValue, 224
				});
				array[5] = new BytePattern(new AddressMeaning(AddressKind.PrecodeFixupThunkRel32, 5), true, new ushort[] { 232, 65282, 65282, 65282, 65282, 94 });
				array[6] = new BytePattern(new AddressMeaning(AddressKind.PrecodeFixupThunkRel32, 5), true, new ushort[] { 232, 65282, 65282, 65282, 65282, 204 });
				array[7] = new BytePattern(new AddressMeaning(AddressKind.Indirect, 6), true, new byte[]
				{
					byte.MaxValue, byte.MaxValue, 0, 0, 0, 0, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
					byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue
				}, new byte[]
				{
					byte.MaxValue, 37, 2, 2, 2, 2, 76, 139, 21, 251,
					15, 0, 0, byte.MaxValue, 37, 253, 15, 0, 0
				});
				array[8] = new BytePattern(new AddressMeaning(AddressKind.PrecodeFixupThunkRel32 | AddressKind.Indirect, 13), true, new byte[]
				{
					byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, 0,
					0, 0, 0
				}, new byte[]
				{
					76, 139, 21, 251, 15, 0, 0, byte.MaxValue, 37, 2,
					2, 2, 2
				});
				array[9] = new BytePattern(new AddressMeaning(AddressKind.Indirect, 18), true, new byte[]
				{
					byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
					byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, 0, 0, 0, 0, byte.MaxValue, byte.MaxValue,
					byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue
				}, new byte[]
				{
					72, 139, 5, 249, 15, 0, 0, 102, byte.MaxValue, 8,
					116, 6, byte.MaxValue, 37, 2, 2, 2, 2, byte.MaxValue, 37,
					248, 15, 0, 0
				});
				array[10] = new BytePattern(new AddressMeaning(AddressKind.Indirect, 6), true, new byte[]
				{
					byte.MaxValue, byte.MaxValue, 0, 0, 0, 0, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
					byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue
				}, new byte[]
				{
					byte.MaxValue, 37, 2, 2, 2, 2, 76, 139, 21, 251,
					63, 0, 0, byte.MaxValue, 37, 253, 63, 0, 0
				});
				array[11] = new BytePattern(new AddressMeaning(AddressKind.PrecodeFixupThunkRel32 | AddressKind.Indirect, 13), true, new byte[]
				{
					byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, 0,
					0, 0, 0
				}, new byte[]
				{
					76, 139, 21, 251, 63, 0, 0, byte.MaxValue, 37, 2,
					2, 2, 2
				});
				array[12] = new BytePattern(new AddressMeaning(AddressKind.Indirect, 18), true, new byte[]
				{
					byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue,
					byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, 0, 0, 0, 0, byte.MaxValue, byte.MaxValue,
					byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue
				}, new byte[]
				{
					72, 139, 5, 249, 63, 0, 0, 102, byte.MaxValue, 8,
					116, 6, byte.MaxValue, 37, 2, 2, 2, 2, byte.MaxValue, 37,
					248, 63, 0, 0
				});
				return new BytePatternCollection(array);
			}
			return new BytePatternCollection(new BytePattern[0]);
		}

		// Token: 0x06001D76 RID: 7542 RVA: 0x00060EB8 File Offset: 0x0005F0B8
		[NullableContext(1)]
		public x86_64Arch(ISystem system)
		{
			this.system = system;
			this.AltEntryFactory = new IcedAltEntryFactory(system, 64);
		}

		// Token: 0x06001D77 RID: 7543 RVA: 0x00060ED8 File Offset: 0x0005F0D8
		public NativeDetourInfo ComputeDetourInfo([NativeInteger] IntPtr from, [NativeInteger] IntPtr to, int sizeHint)
		{
			x86Shared.FixSizeHint(ref sizeHint);
			NativeDetourInfo nativeDetourInfo;
			if (x86Shared.TryRel32Detour(from, to, sizeHint, out nativeDetourInfo))
			{
				return nativeDetourInfo;
			}
			IntPtr intPtr = from + (IntPtr)6;
			IntPtr intPtr2 = intPtr + (IntPtr)int.MinValue;
			if (intPtr2 > intPtr)
			{
				intPtr2 = (IntPtr)0;
			}
			IntPtr intPtr3 = intPtr + (IntPtr)int.MaxValue;
			if (intPtr3 < intPtr)
			{
				intPtr3 = (IntPtr)(-1);
			}
			PositionedAllocationRequest positionedAllocationRequest = new PositionedAllocationRequest(intPtr, intPtr2, intPtr3, new AllocationRequest(IntPtr.Size));
			IAllocatedMemory allocatedMemory;
			if (sizeHint >= x86_64Arch.Rel32Ind64Kind.Instance.Size && this.system.MemoryAllocator.TryAllocateInRange(positionedAllocationRequest, out allocatedMemory))
			{
				return new NativeDetourInfo(from, to, x86_64Arch.Rel32Ind64Kind.Instance, allocatedMemory);
			}
			if (sizeHint < x86_64Arch.Abs64Kind.Instance.Size)
			{
				bool flag;
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler debugLogWarningStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler(79, 1, out flag);
				if (flag)
				{
					debugLogWarningStringHandler.AppendLiteral("Size too small for all known detour kinds; defaulting to Abs64. provided size: ");
					debugLogWarningStringHandler.AppendFormatted<int>(sizeHint);
				}
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Warning(ref debugLogWarningStringHandler);
			}
			return new NativeDetourInfo(from, to, x86_64Arch.Abs64Kind.Instance, null);
		}

		// Token: 0x06001D78 RID: 7544 RVA: 0x000608F9 File Offset: 0x0005EAF9
		public int GetDetourBytes(NativeDetourInfo info, global::System.Span<byte> buffer, [Nullable(2)] out IDisposable allocHandle)
		{
			return DetourKindBase.GetDetourBytes(info, buffer, out allocHandle);
		}

		// Token: 0x06001D79 RID: 7545 RVA: 0x00060FAC File Offset: 0x0005F1AC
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

		// Token: 0x06001D7A RID: 7546 RVA: 0x00060935 File Offset: 0x0005EB35
		public int GetRetargetBytes(NativeDetourInfo original, NativeDetourInfo retarget, global::System.Span<byte> buffer, [Nullable(2)] out IDisposable allocationHandle, out bool needsRepatch, out bool disposeOldAlloc)
		{
			return DetourKindBase.DoRetarget(original, retarget, buffer, out allocationHandle, out needsRepatch, out disposeOldAlloc);
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06001D7B RID: 7547 RVA: 0x00060FDD File Offset: 0x0005F1DD
		private unsafe static global::System.ReadOnlySpan<byte> VtblProxyStubWin
		{
			get
			{
				return new global::System.ReadOnlySpan<byte>((void*)(&<1e2275ac-d19d-4a28-b6b9-9eaed3966103><PrivateImplementationDetails>.74A985B69363DA038C215EBDC95C2DEC71CCAA7EEE4FE7A349F688FAF77E0BAE), 16);
			}
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06001D7C RID: 7548 RVA: 0x00060FEB File Offset: 0x0005F1EB
		private unsafe static global::System.ReadOnlySpan<byte> VtblProxyStubSysV
		{
			get
			{
				return new global::System.ReadOnlySpan<byte>((void*)(&<1e2275ac-d19d-4a28-b6b9-9eaed3966103><PrivateImplementationDetails>.D9C90CF616457576F11A613E9AD2971E209CEC74951E276569E1097ADFEB26D5), 16);
			}
		}

		// Token: 0x06001D7D RID: 7549 RVA: 0x00060FFC File Offset: 0x0005F1FC
		[return: Nullable(new byte[] { 0, 1 })]
		public global::System.ReadOnlyMemory<IAllocatedMemory> CreateNativeVtableProxyStubs(IntPtr vtableBase, int vtableSize)
		{
			global::System.ReadOnlySpan<byte> readOnlySpan;
			int num;
			bool flag;
			if (PlatformDetection.OS.Is(OSKind.Windows))
			{
				readOnlySpan = x86_64Arch.VtblProxyStubWin;
				num = 9;
				flag = true;
			}
			else
			{
				readOnlySpan = x86_64Arch.VtblProxyStubSysV;
				num = 9;
				flag = true;
			}
			return Shared.CreateVtableStubs(this.system, vtableBase, vtableSize, readOnlySpan, num, flag);
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06001D7E RID: 7550 RVA: 0x0006103E File Offset: 0x0005F23E
		private unsafe static global::System.ReadOnlySpan<byte> SpecEntryStub
		{
			get
			{
				return new global::System.ReadOnlySpan<byte>((void*)(&<1e2275ac-d19d-4a28-b6b9-9eaed3966103><PrivateImplementationDetails>.EF9D8CA5CBE169340066F08BC0A169D0779A59AAABC495DBE3FF991D03534944), 23);
			}
		}

		// Token: 0x06001D7F RID: 7551 RVA: 0x0006104C File Offset: 0x0005F24C
		[NullableContext(1)]
		public unsafe IAllocatedMemory CreateSpecialEntryStub(IntPtr target, IntPtr argument)
		{
			int length = x86_64Arch.SpecEntryStub.Length;
			global::System.Span<byte> span = new global::System.Span<byte>(stackalloc byte[(UIntPtr)length], length);
			x86_64Arch.SpecEntryStub.CopyTo(span);
			Unsafe.WriteUnaligned<IntPtr>(span[12], target);
			Unsafe.WriteUnaligned<IntPtr>(span[2], argument);
			return Shared.CreateSingleExecutableStub(this.system, span);
		}

		// Token: 0x04001215 RID: 4629
		[Nullable(2)]
		private BytePatternCollection lazyKnownMethodThunks;

		// Token: 0x04001217 RID: 4631
		[Nullable(1)]
		private static readonly Func<BytePatternCollection> createKnownMethodThunksFunc = new Func<BytePatternCollection>(x86_64Arch.CreateKnownMethodThunks);

		// Token: 0x04001218 RID: 4632
		[Nullable(1)]
		private readonly ISystem system;

		// Token: 0x04001219 RID: 4633
		private const int VtblProxyStubIdxOffs = 9;

		// Token: 0x0400121A RID: 4634
		private const bool VtblProxyStubIdxPremul = true;

		// Token: 0x0400121B RID: 4635
		private const int SpecEntryStubArgOffs = 2;

		// Token: 0x0400121C RID: 4636
		private const int SpecEntryStubTargetOffs = 12;

		// Token: 0x02000537 RID: 1335
		[NullableContext(2)]
		[Nullable(0)]
		private sealed class Abs64Kind : DetourKindBase
		{
			// Token: 0x17000687 RID: 1671
			// (get) Token: 0x06001D81 RID: 7553 RVA: 0x000610C1 File Offset: 0x0005F2C1
			public override int Size
			{
				get
				{
					return 14;
				}
			}

			// Token: 0x06001D82 RID: 7554 RVA: 0x000610C8 File Offset: 0x0005F2C8
			public unsafe override int GetBytes(IntPtr from, IntPtr to, [Nullable(0)] global::System.Span<byte> buffer, object data, out IDisposable allocHandle)
			{
				*buffer[0] = byte.MaxValue;
				*buffer[1] = 37;
				Unsafe.WriteUnaligned<int>(buffer[2], 0);
				Unsafe.WriteUnaligned<long>(buffer[6], (long)to);
				allocHandle = null;
				return this.Size;
			}

			// Token: 0x06001D83 RID: 7555 RVA: 0x0006111C File Offset: 0x0005F31C
			public override bool TryGetRetargetInfo(NativeDetourInfo orig, IntPtr to, int maxSize, out NativeDetourInfo retargetInfo)
			{
				NativeDetourInfo nativeDetourInfo = orig;
				nativeDetourInfo.To = to;
				retargetInfo = nativeDetourInfo;
				return true;
			}

			// Token: 0x06001D84 RID: 7556 RVA: 0x00060A90 File Offset: 0x0005EC90
			public override int DoRetarget(NativeDetourInfo origInfo, IntPtr to, [Nullable(0)] global::System.Span<byte> buffer, object data, out IDisposable allocationHandle, out bool needsRepatch, out bool disposeOldAlloc)
			{
				needsRepatch = true;
				disposeOldAlloc = true;
				return this.GetBytes(origInfo.From, to, buffer, data, out allocationHandle);
			}

			// Token: 0x0400121D RID: 4637
			[Nullable(1)]
			public static readonly x86_64Arch.Abs64Kind Instance = new x86_64Arch.Abs64Kind();
		}

		// Token: 0x02000538 RID: 1336
		[NullableContext(2)]
		[Nullable(0)]
		private sealed class Rel32Ind64Kind : DetourKindBase
		{
			// Token: 0x17000688 RID: 1672
			// (get) Token: 0x06001D87 RID: 7559 RVA: 0x0003E1AB File Offset: 0x0003C3AB
			public override int Size
			{
				get
				{
					return 6;
				}
			}

			// Token: 0x06001D88 RID: 7560 RVA: 0x00061148 File Offset: 0x0005F348
			public unsafe override int GetBytes(IntPtr from, IntPtr to, [Nullable(0)] global::System.Span<byte> buffer, object data, out IDisposable allocHandle)
			{
				Helpers.ThrowIfArgumentNull<object>(data, "data");
				IAllocatedMemory allocatedMemory = (IAllocatedMemory)data;
				*buffer[0] = byte.MaxValue;
				*buffer[1] = 37;
				Unsafe.WriteUnaligned<int>(buffer[2], (int)(allocatedMemory.BaseAddress - (from + (IntPtr)6)));
				Unsafe.WriteUnaligned<IntPtr>(allocatedMemory.Memory[0], to);
				allocHandle = allocatedMemory;
				return this.Size;
			}

			// Token: 0x06001D89 RID: 7561 RVA: 0x000611BC File Offset: 0x0005F3BC
			public override bool TryGetRetargetInfo(NativeDetourInfo orig, IntPtr to, int maxSize, out NativeDetourInfo retargetInfo)
			{
				NativeDetourInfo nativeDetourInfo = orig;
				nativeDetourInfo.To = to;
				retargetInfo = nativeDetourInfo;
				return true;
			}

			// Token: 0x06001D8A RID: 7562 RVA: 0x000611DC File Offset: 0x0005F3DC
			public override int DoRetarget(NativeDetourInfo origInfo, IntPtr to, [Nullable(0)] global::System.Span<byte> buffer, object data, out IDisposable allocationHandle, out bool needsRepatch, out bool disposeOldAlloc)
			{
				if (origInfo.InternalKind == this)
				{
					needsRepatch = false;
					disposeOldAlloc = false;
					Helpers.ThrowIfArgumentNull<object>(data, "data");
					IAllocatedMemory allocatedMemory = (IAllocatedMemory)data;
					Unsafe.WriteUnaligned<IntPtr>(allocatedMemory.Memory[0], to);
					allocationHandle = allocatedMemory;
					return 0;
				}
				needsRepatch = true;
				disposeOldAlloc = true;
				return this.GetBytes(origInfo.From, to, buffer, data, out allocationHandle);
			}

			// Token: 0x0400121E RID: 4638
			[Nullable(1)]
			public static readonly x86_64Arch.Rel32Ind64Kind Instance = new x86_64Arch.Rel32Ind64Kind();
		}
	}
}
