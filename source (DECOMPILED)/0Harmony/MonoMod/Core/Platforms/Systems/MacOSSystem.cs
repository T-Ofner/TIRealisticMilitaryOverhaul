using System;
using System.Buffers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.Win32.SafeHandles;
using MonoMod.Core.Interop;
using MonoMod.Core.Platforms.Memory;
using MonoMod.Core.Utils;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms.Systems
{
	// Token: 0x020004FC RID: 1276
	internal sealed class MacOSSystem : ISystem, IInitialize<IArchitecture>
	{
		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06001C27 RID: 7207 RVA: 0x0003E0D3 File Offset: 0x0003C2D3
		public OSKind Target
		{
			get
			{
				return OSKind.OSX;
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06001C28 RID: 7208 RVA: 0x0005A4BF File Offset: 0x000586BF
		public SystemFeature Features
		{
			get
			{
				return SystemFeature.RWXPages | SystemFeature.RXPages;
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001C29 RID: 7209 RVA: 0x0005AD05 File Offset: 0x00058F05
		public Abi? DefaultAbi { get; }

		// Token: 0x06001C2A RID: 7210 RVA: 0x0005AD10 File Offset: 0x00058F10
		public MacOSSystem()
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
				if ((classifier = MacOSSystem.<>O.<0>__ClassifyAMD64) == null)
				{
					classifier = (MacOSSystem.<>O.<0>__ClassifyAMD64 = new Classifier(SystemVABI.ClassifyAMD64));
				}
				this.DefaultAbi = new Abi?(new Abi(readOnlyMemory, classifier, true));
				return;
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001C2B RID: 7211 RVA: 0x0005AD80 File Offset: 0x00058F80
		[return: Nullable(new byte[] { 1, 2 })]
		public unsafe IEnumerable<string> EnumerateLoadedModuleFiles()
		{
			int count = OSX.task_dyld_info.Count;
			OSX.task_dyld_info task_dyld_info = default(OSX.task_dyld_info);
			if (!OSX.task_info(OSX.mach_task_self(), OSX.task_flavor_t.DyldInfo, &task_dyld_info, &count))
			{
				return ArrayEx.Empty<string>();
			}
			global::System.ReadOnlySpan<OSX.dyld_image_info> infoArray = task_dyld_info.all_image_infos->InfoArray;
			string[] array = new string[infoArray.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = infoArray[i].imageFilePath.ToString();
			}
			return array;
		}

		// Token: 0x06001C2C RID: 7212 RVA: 0x0005AE04 File Offset: 0x00059004
		[return: NativeInteger]
		public IntPtr GetSizeOfReadableMemory(IntPtr start, [NativeInteger] IntPtr guess)
		{
			IntPtr intPtr = (IntPtr)0;
			IntPtr intPtr2;
			IntPtr intPtr3;
			OSX.vm_prot_t vm_prot_t;
			OSX.vm_prot_t vm_prot_t2;
			while (MacOSSystem.GetLocalRegionInfo(start, out intPtr2, out intPtr3, out vm_prot_t, out vm_prot_t2))
			{
				if (intPtr2 > start)
				{
					return intPtr;
				}
				if ((vm_prot_t & OSX.vm_prot_t.Read) <= OSX.vm_prot_t.None)
				{
					return intPtr;
				}
				intPtr += intPtr2 + intPtr3 - start;
				start = intPtr2 + intPtr3;
				if (intPtr >= guess)
				{
					return intPtr;
				}
			}
			return intPtr;
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x0005AE50 File Offset: 0x00059050
		public unsafe void PatchData(PatchTargetKind targetKind, IntPtr patchTarget, global::System.ReadOnlySpan<byte> data, global::System.Span<byte> backup)
		{
			int length = data.Length;
			OSX.vm_prot_t vm_prot_t;
			OSX.vm_prot_t vm_prot_t2;
			bool flag;
			bool flag2;
			bool flag4;
			bool flag5;
			if (MacOSSystem.TryGetProtForMem(patchTarget, length, out vm_prot_t, out vm_prot_t2, out flag, out flag2))
			{
				if (flag)
				{
					bool flag3;
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler debugLogWarningStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler(101, 2, out flag3);
					if (flag3)
					{
						debugLogWarningStringHandler.AppendLiteral("Patch requested for memory which spans multiple memory allocations. Failures may result. (0x");
						debugLogWarningStringHandler.AppendFormatted<IntPtr>(patchTarget, "x16");
						debugLogWarningStringHandler.AppendLiteral(" length ");
						debugLogWarningStringHandler.AppendFormatted<int>(length);
						debugLogWarningStringHandler.AppendLiteral(")");
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Warning(ref debugLogWarningStringHandler);
				}
				flag4 = vm_prot_t2.Has(OSX.vm_prot_t.Write);
				flag5 = vm_prot_t2.Has(OSX.vm_prot_t.Execute);
			}
			else
			{
				if (flag2)
				{
					bool flag3;
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(68, 2, out flag3);
					if (flag3)
					{
						debugLogErrorStringHandler.AppendLiteral("Requested patch of region which was not fully allocated (0x");
						debugLogErrorStringHandler.AppendFormatted<IntPtr>(patchTarget, "x16");
						debugLogErrorStringHandler.AppendLiteral(" length ");
						debugLogErrorStringHandler.AppendFormatted<int>(length);
						debugLogErrorStringHandler.AppendLiteral(")");
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
					throw new InvalidOperationException("Cannot patch unallocated region");
				}
				flag4 = false;
				flag5 = targetKind == PatchTargetKind.Executable;
			}
			if (!flag4)
			{
				Helpers.Assert(!flag, null, "!crossesBoundary");
				MacOSSystem.MakePageWritable(patchTarget);
			}
			global::System.Span<byte> span = new global::System.Span<byte>((void*)patchTarget, data.Length);
			span.TryCopyTo(backup);
			data.CopyTo(span);
			if (flag5)
			{
				OSX.sys_icache_invalidate((void*)patchTarget, (UIntPtr)((IntPtr)data.Length));
			}
		}

		// Token: 0x06001C2E RID: 7214 RVA: 0x0005AF98 File Offset: 0x00059198
		private unsafe static void MakePageWritable([NativeInteger] IntPtr addrInPage)
		{
			IntPtr intPtr;
			IntPtr intPtr2;
			OSX.vm_prot_t vm_prot_t;
			OSX.vm_prot_t vm_prot_t2;
			Helpers.Assert(MacOSSystem.GetLocalRegionInfo(addrInPage, out intPtr, out intPtr2, out vm_prot_t, out vm_prot_t2), null, "GetLocalRegionInfo(addrInPage, out var allocStart, out var allocSize, out var allocProt, out var allocMaxProt)");
			Helpers.Assert(intPtr <= addrInPage, null, "allocStart <= addrInPage");
			if (vm_prot_t.Has(OSX.vm_prot_t.Write))
			{
				return;
			}
			int num = OSX.mach_task_self();
			OSX.kern_return_t kern_return_t;
			bool flag;
			if (vm_prot_t2.Has(OSX.vm_prot_t.Write))
			{
				kern_return_t = OSX.mach_vm_protect(num, (ulong)((long)intPtr), (ulong)((long)intPtr2), false, vm_prot_t | OSX.vm_prot_t.Write);
				if (kern_return_t)
				{
					return;
				}
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(60, 6, out flag);
				if (flag)
				{
					debugLogErrorStringHandler.AppendLiteral("Could not vm_protect page 0x");
					debugLogErrorStringHandler.AppendFormatted<IntPtr>(intPtr, "x16");
					debugLogErrorStringHandler.AppendLiteral("+0x");
					debugLogErrorStringHandler.AppendFormatted<IntPtr>(intPtr2, "x");
					debugLogErrorStringHandler.AppendLiteral(" ");
					debugLogErrorStringHandler.AppendLiteral("from ");
					debugLogErrorStringHandler.AppendFormatted<OSX.VmProtFmtProxy>(OSX.P(vm_prot_t));
					debugLogErrorStringHandler.AppendLiteral(" to ");
					debugLogErrorStringHandler.AppendFormatted<OSX.VmProtFmtProxy>(OSX.P(vm_prot_t | OSX.vm_prot_t.Write));
					debugLogErrorStringHandler.AppendLiteral(" (max prot ");
					debugLogErrorStringHandler.AppendFormatted<OSX.VmProtFmtProxy>(OSX.P(vm_prot_t2));
					debugLogErrorStringHandler.AppendLiteral("): kr = ");
					debugLogErrorStringHandler.AppendFormatted<int>(kern_return_t.Value);
				}
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error("Trying copy/remap instead...");
			}
			if (!vm_prot_t.Has(OSX.vm_prot_t.Read))
			{
				if (!vm_prot_t2.Has(OSX.vm_prot_t.Read))
				{
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(66, 3, out flag);
					if (flag)
					{
						debugLogErrorStringHandler.AppendLiteral("Requested 0x");
						debugLogErrorStringHandler.AppendFormatted<IntPtr>(intPtr, "x16");
						debugLogErrorStringHandler.AppendLiteral("+0x");
						debugLogErrorStringHandler.AppendFormatted<IntPtr>(intPtr2, "x");
						debugLogErrorStringHandler.AppendLiteral(" (max: ");
						debugLogErrorStringHandler.AppendFormatted<OSX.VmProtFmtProxy>(OSX.P(vm_prot_t2));
						debugLogErrorStringHandler.AppendLiteral(") to be made writable, but its not readable!");
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
					throw new NotSupportedException("Cannot make page writable because its not readable");
				}
				kern_return_t = OSX.mach_vm_protect(num, (ulong)((long)intPtr), (ulong)((long)intPtr2), false, vm_prot_t | OSX.vm_prot_t.Read);
				if (!kern_return_t)
				{
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(60, 4, out flag);
					if (flag)
					{
						debugLogErrorStringHandler.AppendLiteral("vm_protect of 0x");
						debugLogErrorStringHandler.AppendFormatted<IntPtr>(intPtr, "x16");
						debugLogErrorStringHandler.AppendLiteral("+0x");
						debugLogErrorStringHandler.AppendFormatted<IntPtr>(intPtr2, "x");
						debugLogErrorStringHandler.AppendLiteral(" (max: ");
						debugLogErrorStringHandler.AppendFormatted<OSX.VmProtFmtProxy>(OSX.P(vm_prot_t2));
						debugLogErrorStringHandler.AppendLiteral(") to become readable failed: kr = ");
						debugLogErrorStringHandler.AppendFormatted<int>(kern_return_t.Value);
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
					throw new NotSupportedException("Could not make page readable for remap");
				}
			}
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(41, 5, out flag);
			if (flag)
			{
				debugLogTraceStringHandler.AppendLiteral("Performing page remap on 0x");
				debugLogTraceStringHandler.AppendFormatted<IntPtr>(intPtr, "x16");
				debugLogTraceStringHandler.AppendLiteral("+0x");
				debugLogTraceStringHandler.AppendFormatted<IntPtr>(intPtr2, "x");
				debugLogTraceStringHandler.AppendLiteral(" from ");
				debugLogTraceStringHandler.AppendFormatted<OSX.VmProtFmtProxy>(OSX.P(vm_prot_t));
				debugLogTraceStringHandler.AppendLiteral("/");
				debugLogTraceStringHandler.AppendFormatted<OSX.VmProtFmtProxy>(OSX.P(vm_prot_t2));
				debugLogTraceStringHandler.AppendLiteral(" to ");
				debugLogTraceStringHandler.AppendFormatted<OSX.VmProtFmtProxy>(OSX.P(vm_prot_t | OSX.vm_prot_t.Write));
			}
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
			OSX.vm_prot_t vm_prot_t3 = vm_prot_t | OSX.vm_prot_t.Write;
			OSX.vm_prot_t vm_prot_t4 = vm_prot_t2 | OSX.vm_prot_t.Write;
			ulong num2;
			kern_return_t = OSX.mach_vm_map(num, &num2, (ulong)((long)intPtr2), 0UL, OSX.vm_flags.Anywhere, 0, 0UL, true, vm_prot_t3, vm_prot_t4, OSX.vm_inherit_t.Copy);
			if (!kern_return_t)
			{
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(36, 1, out flag);
				if (flag)
				{
					debugLogErrorStringHandler.AppendLiteral("Could not allocate new memory! kr = ");
					debugLogErrorStringHandler.AppendFormatted<int>(kern_return_t.Value);
				}
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
				throw new OutOfMemoryException();
			}
			try
			{
				new global::System.Span<byte>(intPtr, (int)intPtr2).CopyTo(new global::System.Span<byte>(num2, (int)intPtr2));
				ulong num3 = (ulong)((long)intPtr2);
				int num4;
				kern_return_t = OSX.mach_make_memory_entry_64(num, &num3, num2, vm_prot_t4, &num4, 0);
				if (!kern_return_t)
				{
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(79, 4, out flag);
					if (flag)
					{
						debugLogErrorStringHandler.AppendLiteral("make_memory_entry(task_self(), size: 0x");
						debugLogErrorStringHandler.AppendFormatted<ulong>(num3, "x");
						debugLogErrorStringHandler.AppendLiteral(", addr: ");
						debugLogErrorStringHandler.AppendFormatted<ulong>(num2, "x16");
						debugLogErrorStringHandler.AppendLiteral(", prot: ");
						debugLogErrorStringHandler.AppendFormatted<OSX.VmProtFmtProxy>(OSX.P(vm_prot_t4));
						debugLogErrorStringHandler.AppendLiteral(", &obj, 0) failed: kr = ");
						debugLogErrorStringHandler.AppendFormatted<int>(kern_return_t.Value);
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
					throw new NotSupportedException("make_memory_entry() failed");
				}
				ulong num5 = (ulong)((long)intPtr);
				kern_return_t = OSX.mach_vm_map(num, &num5, (ulong)((long)intPtr2), 0UL, OSX.vm_flags.Overwrite, num4, 0UL, true, vm_prot_t3, vm_prot_t4, OSX.vm_inherit_t.Copy);
				if (!kern_return_t)
				{
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(78, 10, out flag);
					if (flag)
					{
						debugLogErrorStringHandler.AppendLiteral("vm_map() failed to map over target range: 0x");
						debugLogErrorStringHandler.AppendFormatted<ulong>(num5, "x16");
						debugLogErrorStringHandler.AppendLiteral("+0x");
						debugLogErrorStringHandler.AppendFormatted<IntPtr>(intPtr2, "x");
						debugLogErrorStringHandler.AppendLiteral(" (");
						debugLogErrorStringHandler.AppendFormatted<OSX.VmProtFmtProxy>(OSX.P(vm_prot_t));
						debugLogErrorStringHandler.AppendLiteral("/");
						debugLogErrorStringHandler.AppendFormatted<OSX.VmProtFmtProxy>(OSX.P(vm_prot_t2));
						debugLogErrorStringHandler.AppendLiteral(")");
						debugLogErrorStringHandler.AppendLiteral(" <- (obj ");
						debugLogErrorStringHandler.AppendFormatted<int>(num4);
						debugLogErrorStringHandler.AppendLiteral(") 0x");
						debugLogErrorStringHandler.AppendFormatted<ulong>(num2, "x16");
						debugLogErrorStringHandler.AppendLiteral("+0x");
						debugLogErrorStringHandler.AppendFormatted<IntPtr>(intPtr2, "x");
						debugLogErrorStringHandler.AppendLiteral(" (");
						debugLogErrorStringHandler.AppendFormatted<OSX.VmProtFmtProxy>(OSX.P(vm_prot_t3));
						debugLogErrorStringHandler.AppendLiteral("/");
						debugLogErrorStringHandler.AppendFormatted<OSX.VmProtFmtProxy>(OSX.P(vm_prot_t4));
						debugLogErrorStringHandler.AppendLiteral("), kr = ");
						debugLogErrorStringHandler.AppendFormatted<int>(kern_return_t.Value);
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
					throw new NotSupportedException("vm_map() failed");
				}
			}
			finally
			{
				kern_return_t = OSX.mach_vm_deallocate(num, num2, (ulong)((long)intPtr2));
				if (!kern_return_t)
				{
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(53, 3, out flag);
					if (flag)
					{
						debugLogErrorStringHandler.AppendLiteral("Could not deallocate created memory page 0x");
						debugLogErrorStringHandler.AppendFormatted<ulong>(num2, "x16");
						debugLogErrorStringHandler.AppendLiteral("+0x");
						debugLogErrorStringHandler.AppendFormatted<IntPtr>(intPtr2, "x");
						debugLogErrorStringHandler.AppendLiteral("! kr = ");
						debugLogErrorStringHandler.AppendFormatted<int>(kern_return_t.Value);
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
				}
			}
		}

		// Token: 0x06001C2F RID: 7215 RVA: 0x0005B5DC File Offset: 0x000597DC
		private static bool TryGetProtForMem([NativeInteger] IntPtr addr, int length, out OSX.vm_prot_t maxProt, out OSX.vm_prot_t prot, out bool crossesAllocBoundary, out bool notAllocated)
		{
			maxProt = (OSX.vm_prot_t)(-1);
			prot = (OSX.vm_prot_t)(-1);
			crossesAllocBoundary = false;
			notAllocated = false;
			IntPtr intPtr = addr;
			while (addr < intPtr + (IntPtr)length)
			{
				IntPtr intPtr2;
				IntPtr intPtr3;
				OSX.vm_prot_t vm_prot_t;
				OSX.vm_prot_t vm_prot_t2;
				OSX.kern_return_t localRegionInfo = MacOSSystem.GetLocalRegionInfo(addr, out intPtr2, out intPtr3, out vm_prot_t, out vm_prot_t2);
				if (localRegionInfo)
				{
					if (intPtr2 > addr)
					{
						notAllocated = true;
						return false;
					}
					prot &= vm_prot_t;
					maxProt &= vm_prot_t2;
					addr = intPtr2 + intPtr3;
					if (addr >= intPtr + (IntPtr)length)
					{
						break;
					}
					crossesAllocBoundary = true;
				}
				else
				{
					if (localRegionInfo == OSX.kern_return_t.NoSpace)
					{
						notAllocated = true;
						return false;
					}
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x0005B658 File Offset: 0x00059858
		private unsafe static OSX.kern_return_t GetLocalRegionInfo([NativeInteger] IntPtr origAddr, [NativeInteger] out IntPtr startAddr, [NativeInteger] out IntPtr outSize, out OSX.vm_prot_t prot, out OSX.vm_prot_t maxProt)
		{
			int maxValue = int.MaxValue;
			int count = OSX.vm_region_submap_short_info_64.Count;
			ulong num = (ulong)((long)origAddr);
			ulong num2;
			OSX.vm_region_submap_short_info_64 vm_region_submap_short_info_;
			OSX.kern_return_t kern_return_t = OSX.mach_vm_region_recurse(OSX.mach_task_self(), &num, &num2, &maxValue, &vm_region_submap_short_info_, &count);
			if (!kern_return_t)
			{
				startAddr = (IntPtr)0;
				outSize = (IntPtr)0;
				prot = OSX.vm_prot_t.None;
				maxProt = OSX.vm_prot_t.None;
				return kern_return_t;
			}
			Helpers.Assert(!vm_region_submap_short_info_.is_submap, null, "!info.is_submap");
			startAddr = (IntPtr)num;
			outSize = (IntPtr)num2;
			prot = vm_region_submap_short_info_.protection;
			maxProt = vm_region_submap_short_info_.max_protection;
			return kern_return_t;
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06001C31 RID: 7217 RVA: 0x0005B6DD File Offset: 0x000598DD
		[Nullable(1)]
		public IMemoryAllocator MemoryAllocator
		{
			[NullableContext(1)]
			get;
		} = new QueryingPagedMemoryAllocator(new MacOSSystem.MacOsQueryingAllocator());

		// Token: 0x06001C32 RID: 7218 RVA: 0x0005B6E5 File Offset: 0x000598E5
		[NullableContext(1)]
		void IInitialize<IArchitecture>.Initialize(IArchitecture value)
		{
			this.arch = value;
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001C33 RID: 7219 RVA: 0x0005B6F0 File Offset: 0x000598F0
		[Nullable(2)]
		public INativeExceptionHelper NativeExceptionHelper
		{
			[NullableContext(2)]
			get
			{
				PosixExceptionHelper posixExceptionHelper;
				if ((posixExceptionHelper = this.lazyNativeExceptionHelper) == null)
				{
					posixExceptionHelper = (this.lazyNativeExceptionHelper = this.CreateNativeExceptionHelper());
				}
				return posixExceptionHelper;
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001C34 RID: 7220 RVA: 0x0005B716 File Offset: 0x00059916
		private unsafe static global::System.ReadOnlySpan<byte> NEHTempl
		{
			get
			{
				return new global::System.ReadOnlySpan<byte>((void*)(&<1e2275ac-d19d-4a28-b6b9-9eaed3966103><PrivateImplementationDetails>.D2092BB8F0B39D69931977DCBF7F6A48B0209B37F74004EAB47FA529ECBA7672), 29);
			}
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x0005B724 File Offset: 0x00059924
		[NullableContext(1)]
		private unsafe PosixExceptionHelper CreateNativeExceptionHelper()
		{
			Helpers.Assert(this.arch != null, null, "arch is not null");
			if (this.arch.Target == ArchitectureKind.x86_64)
			{
				string text = "exhelper_macos_x86_64.dylib";
				string text2 = text;
				byte[] array = ArrayPool<byte>.Shared.Rent(MacOSSystem.NEHTempl.Length + 1);
				int num;
				string @string;
				try
				{
					array.AsSpan<byte>().Clear();
					MacOSSystem.NEHTempl.CopyTo(array);
					try
					{
						byte[] array2;
						byte* ptr;
						if ((array2 = array) == null || array2.Length == 0)
						{
							ptr = null;
						}
						else
						{
							ptr = &array2[0];
						}
						num = OSX.MkSTemp(ptr);
					}
					finally
					{
						byte[] array2 = null;
					}
					if (num == -1)
					{
						int errno = OSX.Errno;
						Win32Exception ex = new Win32Exception(errno);
						bool flag;
						<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(55, 2, out flag);
						if (flag)
						{
							debugLogErrorStringHandler.AppendLiteral("Could not create temp file for NativeExceptionHelper: ");
							debugLogErrorStringHandler.AppendFormatted<int>(errno);
							debugLogErrorStringHandler.AppendLiteral(" ");
							debugLogErrorStringHandler.AppendFormatted<Win32Exception>(ex);
						}
						<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
						throw ex;
					}
					@string = Encoding.UTF8.GetString(array, 0, MacOSSystem.NEHTempl.Length);
				}
				finally
				{
					ArrayPool<byte>.Shared.Return(array, false);
				}
				using (SafeFileHandle safeFileHandle = new SafeFileHandle((IntPtr)num, true))
				{
					using (FileStream fileStream = new FileStream(safeFileHandle, FileAccess.Write))
					{
						using (Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(text2))
						{
							Helpers.Assert(manifestResourceStream != null, null, "embedded is not null");
							manifestResourceStream.CopyTo(fileStream);
						}
					}
				}
				return PosixExceptionHelper.CreateHelper(this.arch, @string);
			}
			throw new NotImplementedException("No exception helper for current arch");
		}

		// Token: 0x0400117B RID: 4475
		[Nullable(2)]
		private IArchitecture arch;

		// Token: 0x0400117C RID: 4476
		[Nullable(2)]
		private PosixExceptionHelper lazyNativeExceptionHelper;

		// Token: 0x020004FD RID: 1277
		private sealed class MacOsQueryingAllocator : QueryingMemoryPageAllocatorBase
		{
			// Token: 0x17000635 RID: 1589
			// (get) Token: 0x06001C36 RID: 7222 RVA: 0x0005B908 File Offset: 0x00059B08
			public override uint PageSize { get; }

			// Token: 0x06001C37 RID: 7223 RVA: 0x0005B910 File Offset: 0x00059B10
			public MacOsQueryingAllocator()
			{
				this.PageSize = (uint)OSX.GetPageSize();
			}

			// Token: 0x06001C38 RID: 7224 RVA: 0x0005B924 File Offset: 0x00059B24
			public unsafe override bool TryAllocatePage([NativeInteger] IntPtr size, bool executable, out IntPtr allocated)
			{
				Helpers.Assert((long)size == (long)((ulong)this.PageSize), null, "size == PageSize");
				OSX.vm_prot_t vm_prot_t = (executable ? OSX.vm_prot_t.Execute : OSX.vm_prot_t.None);
				vm_prot_t |= OSX.vm_prot_t.Default;
				ulong num = 0UL;
				OSX.kern_return_t kern_return_t = OSX.mach_vm_map(OSX.mach_task_self(), &num, (ulong)((long)size), 0UL, OSX.vm_flags.Anywhere, 0, 0UL, true, vm_prot_t, vm_prot_t, OSX.vm_inherit_t.Copy);
				if (!kern_return_t)
				{
					bool flag;
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler debugLogErrorStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogErrorStringHandler(41, 1, out flag);
					if (flag)
					{
						debugLogErrorStringHandler.AppendLiteral("Error creating allocation anywhere! kr = ");
						debugLogErrorStringHandler.AppendFormatted<int>(kern_return_t.Value);
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Error(ref debugLogErrorStringHandler);
					allocated = 0;
					return false;
				}
				allocated = (IntPtr)((long)num);
				return true;
			}

			// Token: 0x06001C39 RID: 7225 RVA: 0x0005B9C0 File Offset: 0x00059BC0
			public unsafe override bool TryAllocatePage(IntPtr pageAddr, [NativeInteger] IntPtr size, bool executable, out IntPtr allocated)
			{
				Helpers.Assert((long)size == (long)((ulong)this.PageSize), null, "size == PageSize");
				OSX.vm_prot_t vm_prot_t = (executable ? OSX.vm_prot_t.Execute : OSX.vm_prot_t.None);
				vm_prot_t |= OSX.vm_prot_t.Default;
				ulong num = (ulong)(long)pageAddr;
				OSX.kern_return_t kern_return_t = OSX.mach_vm_map(OSX.mach_task_self(), &num, (ulong)((long)size), 0UL, OSX.vm_flags.Fixed, 0, 0UL, true, vm_prot_t, vm_prot_t, OSX.vm_inherit_t.Copy);
				if (!kern_return_t)
				{
					bool flag;
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogSpamStringHandler debugLogSpamStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogSpamStringHandler(38, 2, out flag);
					if (flag)
					{
						debugLogSpamStringHandler.AppendLiteral("Error creating allocation at 0x");
						debugLogSpamStringHandler.AppendFormatted<ulong>(num, "x16");
						debugLogSpamStringHandler.AppendLiteral(": kr = ");
						debugLogSpamStringHandler.AppendFormatted<int>(kern_return_t.Value);
					}
					<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Spam(ref debugLogSpamStringHandler);
					allocated = 0;
					return false;
				}
				allocated = (IntPtr)((long)num);
				return true;
			}

			// Token: 0x06001C3A RID: 7226 RVA: 0x0005BA7C File Offset: 0x00059C7C
			[NullableContext(2)]
			public override bool TryFreePage(IntPtr pageAddr, [<1e2275ac-d19d-4a28-b6b9-9eaed3966103>NotNullWhen(false)] out string errorMsg)
			{
				OSX.kern_return_t kern_return_t = OSX.mach_vm_deallocate(OSX.mach_task_self(), (ulong)(long)pageAddr, (ulong)this.PageSize);
				if (!kern_return_t)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 1);
					defaultInterpolatedStringHandler.AppendLiteral("Could not deallocate page: kr = ");
					defaultInterpolatedStringHandler.AppendFormatted<int>(kern_return_t.Value);
					errorMsg = defaultInterpolatedStringHandler.ToStringAndClear();
					return false;
				}
				errorMsg = null;
				return true;
			}

			// Token: 0x06001C3B RID: 7227 RVA: 0x0005BADC File Offset: 0x00059CDC
			public override bool TryQueryPage(IntPtr pageAddr, out bool isFree, out IntPtr allocBase, [NativeInteger] out IntPtr allocSize)
			{
				OSX.vm_prot_t vm_prot_t;
				OSX.vm_prot_t vm_prot_t2;
				OSX.kern_return_t localRegionInfo = MacOSSystem.GetLocalRegionInfo(pageAddr, out allocBase, out allocSize, out vm_prot_t, out vm_prot_t2);
				if (localRegionInfo)
				{
					if (allocBase > pageAddr)
					{
						allocSize = allocBase - pageAddr;
						allocBase = pageAddr;
						isFree = true;
						return true;
					}
					isFree = false;
					return true;
				}
				else
				{
					if (localRegionInfo == OSX.kern_return_t.InvalidAddress)
					{
						isFree = true;
						return true;
					}
					isFree = false;
					return false;
				}
			}
		}

		// Token: 0x020004FE RID: 1278
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x0400117E RID: 4478
			public static Classifier <0>__ClassifyAMD64;
		}
	}
}
