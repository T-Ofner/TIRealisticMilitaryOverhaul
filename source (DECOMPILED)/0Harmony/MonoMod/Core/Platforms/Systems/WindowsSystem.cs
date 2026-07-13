using System;
using System.Buffers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using MonoMod.Core.Interop;
using MonoMod.Core.Platforms.Memory;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms.Systems
{
	// Token: 0x02000502 RID: 1282
	internal sealed class WindowsSystem : ISystem, IControlFlowGuard
	{
		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06001C4A RID: 7242 RVA: 0x0001BC03 File Offset: 0x00019E03
		public OSKind Target
		{
			get
			{
				return OSKind.Windows;
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06001C4B RID: 7243 RVA: 0x000196B5 File Offset: 0x000178B5
		public SystemFeature Features
		{
			get
			{
				return SystemFeature.RWXPages;
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06001C4C RID: 7244 RVA: 0x00028841 File Offset: 0x00026A41
		[Nullable(2)]
		public INativeExceptionHelper NativeExceptionHelper
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06001C4D RID: 7245 RVA: 0x0005BD77 File Offset: 0x00059F77
		public Abi? DefaultAbi { get; }

		// Token: 0x06001C4E RID: 7246 RVA: 0x0005BD80 File Offset: 0x00059F80
		[NullableContext(1)]
		private static TypeClassification ClassifyX64(Type type, bool isReturn)
		{
			int managedSize = type.GetManagedSize();
			bool flag = managedSize - 1 <= 1 || managedSize == 4 || managedSize == 8;
			if (flag)
			{
				return TypeClassification.InRegister;
			}
			return TypeClassification.ByReference;
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x0005BDB0 File Offset: 0x00059FB0
		[NullableContext(1)]
		private static TypeClassification ClassifyX86(Type type, bool isReturn)
		{
			if (!isReturn)
			{
				return TypeClassification.OnStack;
			}
			int managedSize = type.GetManagedSize();
			bool flag = managedSize - 1 <= 1 || managedSize == 4;
			if (flag)
			{
				return TypeClassification.InRegister;
			}
			return TypeClassification.ByReference;
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x0005BDE0 File Offset: 0x00059FE0
		public WindowsSystem()
		{
			if (PlatformDetection.Architecture == ArchitectureKind.x86_64)
			{
				global::System.ReadOnlyMemory<SpecialArgumentKind> readOnlyMemory = new SpecialArgumentKind[]
				{
					SpecialArgumentKind.ReturnBuffer,
					SpecialArgumentKind.ThisPointer,
					SpecialArgumentKind.UserArguments
				};
				Classifier classifier;
				if ((classifier = WindowsSystem.<>O.<0>__ClassifyX64) == null)
				{
					classifier = (WindowsSystem.<>O.<0>__ClassifyX64 = new Classifier(WindowsSystem.ClassifyX64));
				}
				this.DefaultAbi = new Abi?(new Abi(readOnlyMemory, classifier, true));
				return;
			}
			if (PlatformDetection.Architecture == ArchitectureKind.x86)
			{
				global::System.ReadOnlyMemory<SpecialArgumentKind> readOnlyMemory2 = new SpecialArgumentKind[]
				{
					SpecialArgumentKind.ThisPointer,
					SpecialArgumentKind.ReturnBuffer,
					SpecialArgumentKind.UserArguments
				};
				Classifier classifier2;
				if ((classifier2 = WindowsSystem.<>O.<1>__ClassifyX86) == null)
				{
					classifier2 = (WindowsSystem.<>O.<1>__ClassifyX86 = new Classifier(WindowsSystem.ClassifyX86));
				}
				this.DefaultAbi = new Abi?(new Abi(readOnlyMemory2, classifier2, true));
			}
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x0005BE94 File Offset: 0x0005A094
		public unsafe void PatchData(PatchTargetKind patchKind, IntPtr patchTarget, global::System.ReadOnlySpan<byte> data, global::System.Span<byte> backup)
		{
			if (patchKind == PatchTargetKind.Executable)
			{
				WindowsSystem.ProtectRWX(patchTarget, (UIntPtr)((IntPtr)data.Length));
			}
			else
			{
				WindowsSystem.ProtectRW(patchTarget, (UIntPtr)((IntPtr)data.Length));
			}
			global::System.Span<byte> span = new global::System.Span<byte>((void*)patchTarget, data.Length);
			span.TryCopyTo(backup);
			data.CopyTo(span);
			if (patchKind == PatchTargetKind.Executable)
			{
				WindowsSystem.FlushInstructionCache(patchTarget, (UIntPtr)((IntPtr)data.Length));
			}
		}

		// Token: 0x06001C52 RID: 7250 RVA: 0x0005BEFC File Offset: 0x0005A0FC
		private unsafe static void ProtectRW(IntPtr addr, [NativeInteger] UIntPtr size)
		{
			uint num;
			if (!Windows.VirtualProtect((void*)addr, size, 4U, &num))
			{
				throw WindowsSystem.LogAllSections(Windows.GetLastError(), addr, size, "ProtectRW");
			}
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x0005BF34 File Offset: 0x0005A134
		private unsafe static void ProtectRWX(IntPtr addr, [NativeInteger] UIntPtr size)
		{
			uint num;
			if (!Windows.VirtualProtect((void*)addr, size, 64U, &num))
			{
				throw WindowsSystem.LogAllSections(Windows.GetLastError(), addr, size, "ProtectRWX");
			}
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x0005BF6B File Offset: 0x0005A16B
		private unsafe static void FlushInstructionCache(IntPtr addr, [NativeInteger] UIntPtr size)
		{
			if (!Windows.FlushInstructionCache(Windows.GetCurrentProcess(), (void*)addr, size))
			{
				throw WindowsSystem.LogAllSections(Windows.GetLastError(), addr, size, "FlushInstructionCache");
			}
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x0005BF97 File Offset: 0x0005A197
		[return: Nullable(new byte[] { 1, 2 })]
		public IEnumerable<string> EnumerateLoadedModuleFiles()
		{
			return from ProcessModule m in Process.GetCurrentProcess().Modules
				select m.FileName;
		}

		// Token: 0x06001C56 RID: 7254 RVA: 0x0005BFCC File Offset: 0x0005A1CC
		[return: NativeInteger]
		public unsafe IntPtr GetSizeOfReadableMemory([NativeInteger] IntPtr start, [NativeInteger] IntPtr guess)
		{
			IntPtr intPtr = (IntPtr)0;
			Windows.MEMORY_BASIC_INFORMATION memory_BASIC_INFORMATION;
			bool flag;
			while (Windows.VirtualQuery(start, &memory_BASIC_INFORMATION, (UIntPtr)((IntPtr)sizeof(Windows.MEMORY_BASIC_INFORMATION))) != 0)
			{
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogSpamStringHandler debugLogSpamStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogSpamStringHandler(56, 4, out flag);
				if (flag)
				{
					debugLogSpamStringHandler.AppendLiteral("VirtualQuery(0x");
					debugLogSpamStringHandler.AppendFormatted<IntPtr>(start, "x16");
					debugLogSpamStringHandler.AppendLiteral(") == { Protect = ");
					debugLogSpamStringHandler.AppendFormatted<uint>(memory_BASIC_INFORMATION.Protect, "x");
					debugLogSpamStringHandler.AppendLiteral(", BaseAddr = ");
					debugLogSpamStringHandler.AppendFormatted<UIntPtr>(memory_BASIC_INFORMATION.BaseAddress, "x16");
					debugLogSpamStringHandler.AppendLiteral(", Size = ");
					debugLogSpamStringHandler.AppendFormatted<UIntPtr>(memory_BASIC_INFORMATION.RegionSize, "x4");
					debugLogSpamStringHandler.AppendLiteral(" }");
				}
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Spam(ref debugLogSpamStringHandler);
				if ((memory_BASIC_INFORMATION.Protect & 102U) <= 0U)
				{
					return intPtr;
				}
				IntPtr intPtr2 = (byte*)memory_BASIC_INFORMATION.BaseAddress + memory_BASIC_INFORMATION.RegionSize;
				intPtr += intPtr2 - start;
				start = intPtr2;
				if (intPtr >= guess)
				{
					return intPtr;
				}
			}
			uint lastError = Windows.GetLastError();
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler debugLogWarningStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler(22, 2, out flag);
			if (flag)
			{
				debugLogWarningStringHandler.AppendLiteral("VirtualQuery failed: ");
				debugLogWarningStringHandler.AppendFormatted<uint>(lastError);
				debugLogWarningStringHandler.AppendLiteral(" ");
				debugLogWarningStringHandler.AppendFormatted(new Win32Exception((int)lastError).Message);
			}
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Warning(ref debugLogWarningStringHandler);
			return (IntPtr)0;
		}

		// Token: 0x06001C57 RID: 7255 RVA: 0x0005C108 File Offset: 0x0005A308
		[NullableContext(1)]
		private unsafe static Exception LogAllSections(uint error, IntPtr src, [NativeInteger] UIntPtr size, [CallerMemberName] string from = "")
		{
			Exception ex = new Win32Exception((int)error);
			if (!<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.IsWritingLog)
			{
				return ex;
			}
			bool flag;
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(47, 3, out flag);
			if (flag)
			{
				debugLogErrorStringHandler.AppendFormatted(from);
				debugLogErrorStringHandler.AppendLiteral(" failed for 0x");
				debugLogErrorStringHandler.AppendFormatted<IntPtr>(src, "X16");
				debugLogErrorStringHandler.AppendLiteral(" + ");
				debugLogErrorStringHandler.AppendFormatted<UIntPtr>(size);
				debugLogErrorStringHandler.AppendLiteral(" - logging all memory sections");
			}
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
			debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(8, 1, out flag);
			if (flag)
			{
				debugLogErrorStringHandler.AppendLiteral("reason: ");
				debugLogErrorStringHandler.AppendFormatted(ex.Message);
			}
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
			try
			{
				IntPtr intPtr = (IntPtr)65536;
				int num = 0;
				Windows.MEMORY_BASIC_INFORMATION memory_BASIC_INFORMATION;
				while (Windows.VirtualQuery((void*)intPtr, &memory_BASIC_INFORMATION, (UIntPtr)((IntPtr)sizeof(Windows.MEMORY_BASIC_INFORMATION))) != 0)
				{
					UIntPtr uintPtr = (UIntPtr)(src + (IntPtr)size);
					void* baseAddress = memory_BASIC_INFORMATION.BaseAddress;
					UIntPtr uintPtr2 = (byte*)baseAddress + memory_BASIC_INFORMATION.RegionSize;
					bool flag2 = baseAddress == uintPtr && src <= (IntPtr)uintPtr2;
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(2, 2, out flag);
					if (flag)
					{
						debugLogTraceStringHandler.AppendFormatted(flag2 ? "*" : "-");
						debugLogTraceStringHandler.AppendLiteral(" #");
						debugLogTraceStringHandler.AppendFormatted<int>(num++);
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
					debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(8, 1, out flag);
					if (flag)
					{
						debugLogTraceStringHandler.AppendLiteral("addr: 0x");
						debugLogTraceStringHandler.AppendFormatted<UIntPtr>(memory_BASIC_INFORMATION.BaseAddress, "X16");
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
					debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(8, 1, out flag);
					if (flag)
					{
						debugLogTraceStringHandler.AppendLiteral("size: 0x");
						debugLogTraceStringHandler.AppendFormatted<UIntPtr>(memory_BASIC_INFORMATION.RegionSize, "X16");
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
					debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(9, 1, out flag);
					if (flag)
					{
						debugLogTraceStringHandler.AppendLiteral("aaddr: 0x");
						debugLogTraceStringHandler.AppendFormatted<UIntPtr>(memory_BASIC_INFORMATION.AllocationBase, "X16");
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
					debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(7, 1, out flag);
					if (flag)
					{
						debugLogTraceStringHandler.AppendLiteral("state: ");
						debugLogTraceStringHandler.AppendFormatted<uint>(memory_BASIC_INFORMATION.State);
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
					debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(6, 1, out flag);
					if (flag)
					{
						debugLogTraceStringHandler.AppendLiteral("type: ");
						debugLogTraceStringHandler.AppendFormatted<uint>(memory_BASIC_INFORMATION.Type);
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
					debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(9, 1, out flag);
					if (flag)
					{
						debugLogTraceStringHandler.AppendLiteral("protect: ");
						debugLogTraceStringHandler.AppendFormatted<uint>(memory_BASIC_INFORMATION.Protect);
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
					debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(10, 1, out flag);
					if (flag)
					{
						debugLogTraceStringHandler.AppendLiteral("aprotect: ");
						debugLogTraceStringHandler.AppendFormatted<uint>(memory_BASIC_INFORMATION.AllocationProtect);
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
					try
					{
						IntPtr intPtr2 = intPtr;
						intPtr = (IntPtr)((byte*)memory_BASIC_INFORMATION.BaseAddress + (ulong)memory_BASIC_INFORMATION.RegionSize);
						if ((long)intPtr > (long)intPtr2)
						{
							continue;
						}
					}
					catch (OverflowException ex2)
					{
						debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(9, 1, out flag);
						if (flag)
						{
							debugLogErrorStringHandler.AppendLiteral("overflow ");
							debugLogErrorStringHandler.AppendFormatted<OverflowException>(ex2);
						}
						<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
					}
					break;
				}
			}
			catch
			{
				throw ex;
			}
			return ex;
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001C58 RID: 7256 RVA: 0x0005C438 File Offset: 0x0005A638
		[Nullable(1)]
		public IMemoryAllocator MemoryAllocator
		{
			[NullableContext(1)]
			get;
		} = new QueryingPagedMemoryAllocator(new WindowsSystem.PageAllocator());

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06001C59 RID: 7257 RVA: 0x0005C440 File Offset: 0x0005A640
		bool IControlFlowGuard.IsSupported
		{
			get
			{
				return Windows.HasSetProcessValidCallTargets;
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06001C5A RID: 7258 RVA: 0x0005C447 File Offset: 0x0005A647
		int IControlFlowGuard.TargetAlignmentRequirement
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x06001C5B RID: 7259 RVA: 0x0005C44C File Offset: 0x0005A64C
		unsafe void IControlFlowGuard.RegisterValidIndirectCallTargets(void* memoryRegionStart, [NativeInteger] IntPtr memoryRegionLength, [NativeInteger] global::System.ReadOnlySpan<IntPtr> validTargetsInMemoryRegion)
		{
			Windows.CFG_CALL_TARGET_INFO[] array = ArrayPool<Windows.CFG_CALL_TARGET_INFO>.Shared.Rent(validTargetsInMemoryRegion.Length);
			for (int i = 0; i < validTargetsInMemoryRegion.Length; i++)
			{
				IntPtr intPtr = *validTargetsInMemoryRegion[i];
				array[i] = new Windows.CFG_CALL_TARGET_INFO
				{
					Offset = (UIntPtr)intPtr,
					Flags = (UIntPtr)((IntPtr)9)
				};
			}
			Windows.CFG_CALL_TARGET_INFO[] array2;
			Windows.CFG_CALL_TARGET_INFO* ptr;
			if ((array2 = array) == null || array2.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array2[0];
			}
			Windows.TrySetProcessValidCallTargets(memoryRegionStart, (UIntPtr)memoryRegionLength, (uint)validTargetsInMemoryRegion.Length, ptr);
			array2 = null;
			ArrayPool<Windows.CFG_CALL_TARGET_INFO>.Shared.Return(array, false);
		}

		// Token: 0x02000503 RID: 1283
		private sealed class PageAllocator : QueryingMemoryPageAllocatorBase
		{
			// Token: 0x1700063F RID: 1599
			// (get) Token: 0x06001C5C RID: 7260 RVA: 0x0005C4E6 File Offset: 0x0005A6E6
			public override uint PageSize { get; }

			// Token: 0x06001C5D RID: 7261 RVA: 0x0005C4F0 File Offset: 0x0005A6F0
			public unsafe PageAllocator()
			{
				Windows.SYSTEM_INFO system_INFO;
				Windows.GetSystemInfo(&system_INFO);
				this.PageSize = system_INFO.dwPageSize;
			}

			// Token: 0x06001C5E RID: 7262 RVA: 0x0005C518 File Offset: 0x0005A718
			public override bool TryAllocatePage([NativeInteger] IntPtr size, bool executable, out IntPtr allocated)
			{
				int num = (executable ? 64 : 4);
				allocated = (IntPtr)Windows.VirtualAlloc(null, (UIntPtr)size, 12288U, (uint)num);
				return allocated != IntPtr.Zero;
			}

			// Token: 0x06001C5F RID: 7263 RVA: 0x0005C550 File Offset: 0x0005A750
			public unsafe override bool TryAllocatePage(IntPtr pageAddr, [NativeInteger] IntPtr size, bool executable, out IntPtr allocated)
			{
				int num = (executable ? 64 : 4);
				allocated = (IntPtr)Windows.VirtualAlloc((void*)pageAddr, (UIntPtr)size, 12288U, (uint)num);
				return allocated != IntPtr.Zero;
			}

			// Token: 0x06001C60 RID: 7264 RVA: 0x0005C58D File Offset: 0x0005A78D
			[NullableContext(2)]
			public unsafe override bool TryFreePage(IntPtr pageAddr, [<1e2275ac-d19d-4a28-b6b9-9eaed3966103>NotNullWhen(false)] out string errorMsg)
			{
				if (!Windows.VirtualFree((void*)pageAddr, (UIntPtr)((IntPtr)0), 32768U))
				{
					errorMsg = new Win32Exception((int)Windows.GetLastError()).Message;
					return false;
				}
				errorMsg = null;
				return true;
			}

			// Token: 0x06001C61 RID: 7265 RVA: 0x0005C5C0 File Offset: 0x0005A7C0
			public unsafe override bool TryQueryPage(IntPtr pageAddr, out bool isFree, out IntPtr allocBase, [NativeInteger] out IntPtr allocSize)
			{
				Windows.MEMORY_BASIC_INFORMATION memory_BASIC_INFORMATION;
				if (Windows.VirtualQuery((void*)pageAddr, &memory_BASIC_INFORMATION, (UIntPtr)((IntPtr)sizeof(Windows.MEMORY_BASIC_INFORMATION))) != 0)
				{
					isFree = memory_BASIC_INFORMATION.State == 65536U;
					allocBase = (isFree ? memory_BASIC_INFORMATION.BaseAddress : memory_BASIC_INFORMATION.AllocationBase);
					allocSize = pageAddr + (IntPtr)memory_BASIC_INFORMATION.RegionSize - allocBase;
					return true;
				}
				isFree = false;
				allocBase = IntPtr.Zero;
				allocSize = (IntPtr)0;
				return false;
			}
		}

		// Token: 0x02000504 RID: 1284
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04001189 RID: 4489
			public static Classifier <0>__ClassifyX64;

			// Token: 0x0400118A RID: 4490
			public static Classifier <1>__ClassifyX86;
		}
	}
}
