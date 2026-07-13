using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using MonoMod.Utils;

namespace MonoMod.Core.Interop
{
	// Token: 0x020005CB RID: 1483
	internal static class Windows
	{
		// Token: 0x06001EF9 RID: 7929
		[DllImport("kernel32", ExactSpelling = true)]
		public unsafe static extern void* VirtualAlloc(void* lpAddress, [NativeInteger] UIntPtr dwSize, uint flAllocationType, uint flProtect);

		// Token: 0x06001EFA RID: 7930
		[DllImport("kernel32", ExactSpelling = true)]
		public unsafe static extern Windows.BOOL VirtualProtect(void* lpAddress, [NativeInteger] UIntPtr dwSize, uint flNewProtect, uint* lpflOldProtect);

		// Token: 0x06001EFB RID: 7931
		[DllImport("kernel32", ExactSpelling = true)]
		public unsafe static extern Windows.BOOL VirtualFree(void* lpAddress, [NativeInteger] UIntPtr dwSize, uint dwFreeType);

		// Token: 0x06001EFC RID: 7932
		[DllImport("kernel32", ExactSpelling = true)]
		[return: NativeInteger]
		public unsafe static extern UIntPtr VirtualQuery(void* lpAddress, Windows.MEMORY_BASIC_INFORMATION* lpBuffer, [NativeInteger] UIntPtr dwLength);

		// Token: 0x06001EFD RID: 7933
		[DllImport("kernel32", ExactSpelling = true)]
		public unsafe static extern void GetSystemInfo(Windows.SYSTEM_INFO* lpSystemInfo);

		// Token: 0x06001EFE RID: 7934
		[DllImport("kernel32", ExactSpelling = true)]
		public static extern Windows.HANDLE GetCurrentProcess();

		// Token: 0x06001EFF RID: 7935
		[DllImport("kernel32", ExactSpelling = true)]
		public unsafe static extern Windows.BOOL FlushInstructionCache(Windows.HANDLE hProcess, void* lpBaseAddress, [NativeInteger] UIntPtr dwSize);

		// Token: 0x06001F00 RID: 7936
		[DllImport("kernel32", ExactSpelling = true)]
		public static extern uint GetLastError();

		// Token: 0x06001F01 RID: 7937
		[DllImport("kernelbase", ExactSpelling = true)]
		private unsafe static extern Windows.BOOL SetProcessValidCallTargets(Windows.HANDLE hProcess, void* VirtualAddress, [NativeInteger] UIntPtr RegionSize, uint NumberOfOffsets, Windows.CFG_CALL_TARGET_INFO* OffsetInformation);

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06001F02 RID: 7938 RVA: 0x000638D8 File Offset: 0x00061AD8
		public static bool HasSetProcessValidCallTargets
		{
			get
			{
				bool flag = Windows.hasSetProcessValidCallTargets.GetValueOrDefault();
				if (Windows.hasSetProcessValidCallTargets == null)
				{
					flag = Windows.<get_HasSetProcessValidCallTargets>g__DoGet|101_0();
					Windows.hasSetProcessValidCallTargets = new bool?(flag);
					return flag;
				}
				return flag;
			}
		}

		// Token: 0x06001F03 RID: 7939 RVA: 0x00063910 File Offset: 0x00061B10
		public unsafe static Windows.BOOL TrySetProcessValidCallTargets(void* VirtualAddress, [NativeInteger] UIntPtr RegionSize, uint NumberOfOffsets, Windows.CFG_CALL_TARGET_INFO* OffsetInformation)
		{
			if (Windows.HasSetProcessValidCallTargets)
			{
				return Windows.SetProcessValidCallTargets(Windows.GetCurrentProcess(), VirtualAddress, RegionSize, NumberOfOffsets, OffsetInformation);
			}
			return false;
		}

		// Token: 0x06001F04 RID: 7940 RVA: 0x00063930 File Offset: 0x00061B30
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool <get_HasSetProcessValidCallTargets>g__DoGet|101_0()
		{
			IntPtr intPtr = DynDll.OpenLibrary("kernelbase");
			bool flag;
			try
			{
				IntPtr intPtr2;
				flag = intPtr.TryGetExport("SetProcessValidCallTargets", out intPtr2);
			}
			finally
			{
				DynDll.CloseLibrary(intPtr);
			}
			return flag;
		}

		// Token: 0x0400150E RID: 5390
		public const int MEM_COMMIT = 4096;

		// Token: 0x0400150F RID: 5391
		public const int MEM_RESERVE = 8192;

		// Token: 0x04001510 RID: 5392
		public const int MEM_REPLACE_PLACEHOLDER = 16384;

		// Token: 0x04001511 RID: 5393
		public const int MEM_RESERVE_PLACEHOLDER = 262144;

		// Token: 0x04001512 RID: 5394
		public const int MEM_RESET = 524288;

		// Token: 0x04001513 RID: 5395
		public const int MEM_TOP_DOWN = 1048576;

		// Token: 0x04001514 RID: 5396
		public const int MEM_WRITE_WATCH = 2097152;

		// Token: 0x04001515 RID: 5397
		public const int MEM_PHYSICAL = 4194304;

		// Token: 0x04001516 RID: 5398
		public const int MEM_ROTATE = 8388608;

		// Token: 0x04001517 RID: 5399
		public const int MEM_DIFFERENT_IMAGE_BASE_OK = 8388608;

		// Token: 0x04001518 RID: 5400
		public const int MEM_RESET_UNDO = 16777216;

		// Token: 0x04001519 RID: 5401
		public const int MEM_LARGE_PAGES = 536870912;

		// Token: 0x0400151A RID: 5402
		public const uint MEM_4MB_PAGES = 2147483648U;

		// Token: 0x0400151B RID: 5403
		public const int MEM_64K_PAGES = 541065216;

		// Token: 0x0400151C RID: 5404
		public const int MEM_UNMAP_WITH_TRANSIENT_BOOST = 1;

		// Token: 0x0400151D RID: 5405
		public const int MEM_COALESCE_PLACEHOLDERS = 1;

		// Token: 0x0400151E RID: 5406
		public const int MEM_PRESERVE_PLACEHOLDER = 2;

		// Token: 0x0400151F RID: 5407
		public const int MEM_DECOMMIT = 16384;

		// Token: 0x04001520 RID: 5408
		public const int MEM_RELEASE = 32768;

		// Token: 0x04001521 RID: 5409
		public const int MEM_FREE = 65536;

		// Token: 0x04001522 RID: 5410
		public const int MEM_EXTENDED_PARAMETER_GRAPHICS = 1;

		// Token: 0x04001523 RID: 5411
		public const int MEM_EXTENDED_PARAMETER_NONPAGED = 2;

		// Token: 0x04001524 RID: 5412
		public const int MEM_EXTENDED_PARAMETER_ZERO_PAGES_OPTIONAL = 4;

		// Token: 0x04001525 RID: 5413
		public const int MEM_EXTENDED_PARAMETER_NONPAGED_LARGE = 8;

		// Token: 0x04001526 RID: 5414
		public const int MEM_EXTENDED_PARAMETER_NONPAGED_HUGE = 16;

		// Token: 0x04001527 RID: 5415
		public const int MEM_EXTENDED_PARAMETER_SOFT_FAULT_PAGES = 32;

		// Token: 0x04001528 RID: 5416
		public const int MEM_EXTENDED_PARAMETER_EC_CODE = 64;

		// Token: 0x04001529 RID: 5417
		public const int MEM_EXTENDED_PARAMETER_IMAGE_NO_HPAT = 128;

		// Token: 0x0400152A RID: 5418
		public const long MEM_EXTENDED_PARAMETER_NUMA_NODE_MANDATORY = -9223372036854775808L;

		// Token: 0x0400152B RID: 5419
		public const int MEM_EXTENDED_PARAMETER_TYPE_BITS = 8;

		// Token: 0x0400152C RID: 5420
		public const ulong MEM_DEDICATED_ATTRIBUTE_NOT_SPECIFIED = 18446744073709551615UL;

		// Token: 0x0400152D RID: 5421
		public const int MEM_PRIVATE = 131072;

		// Token: 0x0400152E RID: 5422
		public const int MEM_MAPPED = 262144;

		// Token: 0x0400152F RID: 5423
		public const int MEM_IMAGE = 16777216;

		// Token: 0x04001530 RID: 5424
		public const int PAGE_NOACCESS = 1;

		// Token: 0x04001531 RID: 5425
		public const int PAGE_READONLY = 2;

		// Token: 0x04001532 RID: 5426
		public const int PAGE_READWRITE = 4;

		// Token: 0x04001533 RID: 5427
		public const int PAGE_WRITECOPY = 8;

		// Token: 0x04001534 RID: 5428
		public const int PAGE_EXECUTE = 16;

		// Token: 0x04001535 RID: 5429
		public const int PAGE_EXECUTE_READ = 32;

		// Token: 0x04001536 RID: 5430
		public const int PAGE_EXECUTE_READWRITE = 64;

		// Token: 0x04001537 RID: 5431
		public const int PAGE_EXECUTE_WRITECOPY = 128;

		// Token: 0x04001538 RID: 5432
		public const int PAGE_GUARD = 256;

		// Token: 0x04001539 RID: 5433
		public const int PAGE_NOCACHE = 512;

		// Token: 0x0400153A RID: 5434
		public const int PAGE_WRITECOMBINE = 1024;

		// Token: 0x0400153B RID: 5435
		public const int PAGE_GRAPHICS_NOACCESS = 2048;

		// Token: 0x0400153C RID: 5436
		public const int PAGE_GRAPHICS_READONLY = 4096;

		// Token: 0x0400153D RID: 5437
		public const int PAGE_GRAPHICS_READWRITE = 8192;

		// Token: 0x0400153E RID: 5438
		public const int PAGE_GRAPHICS_EXECUTE = 16384;

		// Token: 0x0400153F RID: 5439
		public const int PAGE_GRAPHICS_EXECUTE_READ = 32768;

		// Token: 0x04001540 RID: 5440
		public const int PAGE_GRAPHICS_EXECUTE_READWRITE = 65536;

		// Token: 0x04001541 RID: 5441
		public const int PAGE_GRAPHICS_COHERENT = 131072;

		// Token: 0x04001542 RID: 5442
		public const int PAGE_GRAPHICS_NOCACHE = 262144;

		// Token: 0x04001543 RID: 5443
		public const uint PAGE_ENCLAVE_THREAD_CONTROL = 2147483648U;

		// Token: 0x04001544 RID: 5444
		public const uint PAGE_REVERT_TO_FILE_MAP = 2147483648U;

		// Token: 0x04001545 RID: 5445
		public const int PAGE_TARGETS_NO_UPDATE = 1073741824;

		// Token: 0x04001546 RID: 5446
		public const int PAGE_TARGETS_INVALID = 1073741824;

		// Token: 0x04001547 RID: 5447
		public const int PAGE_ENCLAVE_UNVALIDATED = 536870912;

		// Token: 0x04001548 RID: 5448
		public const int PAGE_ENCLAVE_MASK = 268435456;

		// Token: 0x04001549 RID: 5449
		public const int PAGE_ENCLAVE_DECOMMIT = 268435456;

		// Token: 0x0400154A RID: 5450
		public const int PAGE_ENCLAVE_SS_FIRST = 268435457;

		// Token: 0x0400154B RID: 5451
		public const int PAGE_ENCLAVE_SS_REST = 268435458;

		// Token: 0x0400154C RID: 5452
		public const int PROCESSOR_ARCHITECTURE_INTEL = 0;

		// Token: 0x0400154D RID: 5453
		public const int PROCESSOR_ARCHITECTURE_MIPS = 1;

		// Token: 0x0400154E RID: 5454
		public const int PROCESSOR_ARCHITECTURE_ALPHA = 2;

		// Token: 0x0400154F RID: 5455
		public const int PROCESSOR_ARCHITECTURE_PPC = 3;

		// Token: 0x04001550 RID: 5456
		public const int PROCESSOR_ARCHITECTURE_SHX = 4;

		// Token: 0x04001551 RID: 5457
		public const int PROCESSOR_ARCHITECTURE_ARM = 5;

		// Token: 0x04001552 RID: 5458
		public const int PROCESSOR_ARCHITECTURE_IA64 = 6;

		// Token: 0x04001553 RID: 5459
		public const int PROCESSOR_ARCHITECTURE_ALPHA64 = 7;

		// Token: 0x04001554 RID: 5460
		public const int PROCESSOR_ARCHITECTURE_MSIL = 8;

		// Token: 0x04001555 RID: 5461
		public const int PROCESSOR_ARCHITECTURE_AMD64 = 9;

		// Token: 0x04001556 RID: 5462
		public const int PROCESSOR_ARCHITECTURE_IA32_ON_WIN64 = 10;

		// Token: 0x04001557 RID: 5463
		public const int PROCESSOR_ARCHITECTURE_NEUTRAL = 11;

		// Token: 0x04001558 RID: 5464
		public const int PROCESSOR_ARCHITECTURE_ARM64 = 12;

		// Token: 0x04001559 RID: 5465
		public const int PROCESSOR_ARCHITECTURE_ARM32_ON_WIN64 = 13;

		// Token: 0x0400155A RID: 5466
		public const int PROCESSOR_ARCHITECTURE_IA32_ON_ARM64 = 14;

		// Token: 0x0400155B RID: 5467
		public const int PROCESSOR_ARCHITECTURE_UNKNOWN = 65535;

		// Token: 0x0400155C RID: 5468
		public const int CFG_CALL_TARGET_VALID = 1;

		// Token: 0x0400155D RID: 5469
		public const int CFG_CALL_TARGET_PROCESSED = 2;

		// Token: 0x0400155E RID: 5470
		public const int CFG_CALL_TARGET_CONVERT_EXPORT_SUPPRESSED_TO_VALID = 4;

		// Token: 0x0400155F RID: 5471
		public const int CFG_CALL_TARGET_VALID_XFG = 8;

		// Token: 0x04001560 RID: 5472
		public const int CFG_CALL_TARGET_CONVERT_XFG_TO_CFG = 16;

		// Token: 0x04001561 RID: 5473
		private static bool? hasSetProcessValidCallTargets;

		// Token: 0x020005CC RID: 1484
		[Conditional("NEVER")]
		[AttributeUsage(AttributeTargets.All)]
		private sealed class SetsLastSystemErrorAttribute : Attribute
		{
		}

		// Token: 0x020005CD RID: 1485
		[Conditional("NEVER")]
		[AttributeUsage(AttributeTargets.All)]
		private sealed class NativeTypeNameAttribute : Attribute
		{
			// Token: 0x06001F06 RID: 7942 RVA: 0x00002057 File Offset: 0x00000257
			[NullableContext(1)]
			public NativeTypeNameAttribute(string x)
			{
			}
		}

		// Token: 0x020005CE RID: 1486
		public struct MEMORY_BASIC_INFORMATION
		{
			// Token: 0x04001562 RID: 5474
			public unsafe void* BaseAddress;

			// Token: 0x04001563 RID: 5475
			public unsafe void* AllocationBase;

			// Token: 0x04001564 RID: 5476
			public uint AllocationProtect;

			// Token: 0x04001565 RID: 5477
			[NativeInteger]
			public UIntPtr RegionSize;

			// Token: 0x04001566 RID: 5478
			public uint State;

			// Token: 0x04001567 RID: 5479
			public uint Protect;

			// Token: 0x04001568 RID: 5480
			public uint Type;
		}

		// Token: 0x020005CF RID: 1487
		public struct SYSTEM_INFO
		{
			// Token: 0x17000714 RID: 1812
			// (get) Token: 0x06001F07 RID: 7943 RVA: 0x00063970 File Offset: 0x00061B70
			[UnscopedRef]
			public ref uint dwOemId
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return ref this.Anonymous.dwOemId;
				}
			}

			// Token: 0x17000715 RID: 1813
			// (get) Token: 0x06001F08 RID: 7944 RVA: 0x0006397D File Offset: 0x00061B7D
			[UnscopedRef]
			public ref ushort wProcessorArchitecture
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return ref this.Anonymous.Anonymous.wProcessorArchitecture;
				}
			}

			// Token: 0x17000716 RID: 1814
			// (get) Token: 0x06001F09 RID: 7945 RVA: 0x0006398F File Offset: 0x00061B8F
			[UnscopedRef]
			public ref ushort wReserved
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return ref this.Anonymous.Anonymous.wReserved;
				}
			}

			// Token: 0x04001569 RID: 5481
			public Windows.SYSTEM_INFO._Anonymous_e__Union Anonymous;

			// Token: 0x0400156A RID: 5482
			public uint dwPageSize;

			// Token: 0x0400156B RID: 5483
			public unsafe void* lpMinimumApplicationAddress;

			// Token: 0x0400156C RID: 5484
			public unsafe void* lpMaximumApplicationAddress;

			// Token: 0x0400156D RID: 5485
			[NativeInteger]
			public UIntPtr dwActiveProcessorMask;

			// Token: 0x0400156E RID: 5486
			public uint dwNumberOfProcessors;

			// Token: 0x0400156F RID: 5487
			public uint dwProcessorType;

			// Token: 0x04001570 RID: 5488
			public uint dwAllocationGranularity;

			// Token: 0x04001571 RID: 5489
			public ushort wProcessorLevel;

			// Token: 0x04001572 RID: 5490
			public ushort wProcessorRevision;

			// Token: 0x020005D0 RID: 1488
			[StructLayout(LayoutKind.Explicit)]
			public struct _Anonymous_e__Union
			{
				// Token: 0x04001573 RID: 5491
				[FieldOffset(0)]
				public uint dwOemId;

				// Token: 0x04001574 RID: 5492
				[FieldOffset(0)]
				public Windows.SYSTEM_INFO._Anonymous_e__Union._Anonymous_e__Struct Anonymous;

				// Token: 0x020005D1 RID: 1489
				public struct _Anonymous_e__Struct
				{
					// Token: 0x04001575 RID: 5493
					public ushort wProcessorArchitecture;

					// Token: 0x04001576 RID: 5494
					public ushort wReserved;
				}
			}
		}

		// Token: 0x020005D2 RID: 1490
		public readonly struct BOOL : IComparable, IComparable<Windows.BOOL>, IEquatable<Windows.BOOL>, IFormattable
		{
			// Token: 0x06001F0A RID: 7946 RVA: 0x000639A1 File Offset: 0x00061BA1
			public BOOL(int value)
			{
				this.Value = value;
			}

			// Token: 0x17000717 RID: 1815
			// (get) Token: 0x06001F0B RID: 7947 RVA: 0x000639AA File Offset: 0x00061BAA
			public static Windows.BOOL FALSE
			{
				get
				{
					return new Windows.BOOL(0);
				}
			}

			// Token: 0x17000718 RID: 1816
			// (get) Token: 0x06001F0C RID: 7948 RVA: 0x000639B2 File Offset: 0x00061BB2
			public static Windows.BOOL TRUE
			{
				get
				{
					return new Windows.BOOL(1);
				}
			}

			// Token: 0x06001F0D RID: 7949 RVA: 0x000639BA File Offset: 0x00061BBA
			public static bool operator ==(Windows.BOOL left, Windows.BOOL right)
			{
				return left.Value == right.Value;
			}

			// Token: 0x06001F0E RID: 7950 RVA: 0x000639CA File Offset: 0x00061BCA
			public static bool operator !=(Windows.BOOL left, Windows.BOOL right)
			{
				return left.Value != right.Value;
			}

			// Token: 0x06001F0F RID: 7951 RVA: 0x000639DD File Offset: 0x00061BDD
			public static bool operator <(Windows.BOOL left, Windows.BOOL right)
			{
				return left.Value < right.Value;
			}

			// Token: 0x06001F10 RID: 7952 RVA: 0x000639ED File Offset: 0x00061BED
			public static bool operator <=(Windows.BOOL left, Windows.BOOL right)
			{
				return left.Value <= right.Value;
			}

			// Token: 0x06001F11 RID: 7953 RVA: 0x00063A00 File Offset: 0x00061C00
			public static bool operator >(Windows.BOOL left, Windows.BOOL right)
			{
				return left.Value > right.Value;
			}

			// Token: 0x06001F12 RID: 7954 RVA: 0x00063A10 File Offset: 0x00061C10
			public static bool operator >=(Windows.BOOL left, Windows.BOOL right)
			{
				return left.Value >= right.Value;
			}

			// Token: 0x06001F13 RID: 7955 RVA: 0x00063A23 File Offset: 0x00061C23
			public static implicit operator bool(Windows.BOOL value)
			{
				return value.Value != 0;
			}

			// Token: 0x06001F14 RID: 7956 RVA: 0x00063A2E File Offset: 0x00061C2E
			public static implicit operator Windows.BOOL(bool value)
			{
				return new Windows.BOOL((value > false) ? 1 : 0);
			}

			// Token: 0x06001F15 RID: 7957 RVA: 0x00063A39 File Offset: 0x00061C39
			public static bool operator false(Windows.BOOL value)
			{
				return value.Value == 0;
			}

			// Token: 0x06001F16 RID: 7958 RVA: 0x00063A23 File Offset: 0x00061C23
			public static bool operator true(Windows.BOOL value)
			{
				return value.Value != 0;
			}

			// Token: 0x06001F17 RID: 7959 RVA: 0x00063A44 File Offset: 0x00061C44
			public static implicit operator Windows.BOOL(byte value)
			{
				return new Windows.BOOL((int)value);
			}

			// Token: 0x06001F18 RID: 7960 RVA: 0x00063A4C File Offset: 0x00061C4C
			public static explicit operator byte(Windows.BOOL value)
			{
				return (byte)value.Value;
			}

			// Token: 0x06001F19 RID: 7961 RVA: 0x00063A44 File Offset: 0x00061C44
			public static implicit operator Windows.BOOL(short value)
			{
				return new Windows.BOOL((int)value);
			}

			// Token: 0x06001F1A RID: 7962 RVA: 0x00063A55 File Offset: 0x00061C55
			public static explicit operator short(Windows.BOOL value)
			{
				return (short)value.Value;
			}

			// Token: 0x06001F1B RID: 7963 RVA: 0x00063A44 File Offset: 0x00061C44
			public static implicit operator Windows.BOOL(int value)
			{
				return new Windows.BOOL(value);
			}

			// Token: 0x06001F1C RID: 7964 RVA: 0x00063A5E File Offset: 0x00061C5E
			public static implicit operator int(Windows.BOOL value)
			{
				return value.Value;
			}

			// Token: 0x06001F1D RID: 7965 RVA: 0x00063A66 File Offset: 0x00061C66
			public static explicit operator Windows.BOOL(long value)
			{
				return new Windows.BOOL((int)value);
			}

			// Token: 0x06001F1E RID: 7966 RVA: 0x00063A6F File Offset: 0x00061C6F
			public static implicit operator long(Windows.BOOL value)
			{
				return (long)value.Value;
			}

			// Token: 0x06001F1F RID: 7967 RVA: 0x00063A66 File Offset: 0x00061C66
			public static explicit operator Windows.BOOL([NativeInteger] IntPtr value)
			{
				return new Windows.BOOL((int)value);
			}

			// Token: 0x06001F20 RID: 7968 RVA: 0x00063A78 File Offset: 0x00061C78
			[return: NativeInteger]
			public static implicit operator IntPtr(Windows.BOOL value)
			{
				return (IntPtr)value.Value;
			}

			// Token: 0x06001F21 RID: 7969 RVA: 0x00063A44 File Offset: 0x00061C44
			public static implicit operator Windows.BOOL(sbyte value)
			{
				return new Windows.BOOL((int)value);
			}

			// Token: 0x06001F22 RID: 7970 RVA: 0x00063A81 File Offset: 0x00061C81
			public static explicit operator sbyte(Windows.BOOL value)
			{
				return (sbyte)value.Value;
			}

			// Token: 0x06001F23 RID: 7971 RVA: 0x00063A44 File Offset: 0x00061C44
			public static implicit operator Windows.BOOL(ushort value)
			{
				return new Windows.BOOL((int)value);
			}

			// Token: 0x06001F24 RID: 7972 RVA: 0x00063A8A File Offset: 0x00061C8A
			public static explicit operator ushort(Windows.BOOL value)
			{
				return (ushort)value.Value;
			}

			// Token: 0x06001F25 RID: 7973 RVA: 0x00063A44 File Offset: 0x00061C44
			public static explicit operator Windows.BOOL(uint value)
			{
				return new Windows.BOOL((int)value);
			}

			// Token: 0x06001F26 RID: 7974 RVA: 0x00063A5E File Offset: 0x00061C5E
			public static explicit operator uint(Windows.BOOL value)
			{
				return (uint)value.Value;
			}

			// Token: 0x06001F27 RID: 7975 RVA: 0x00063A66 File Offset: 0x00061C66
			public static explicit operator Windows.BOOL(ulong value)
			{
				return new Windows.BOOL((int)value);
			}

			// Token: 0x06001F28 RID: 7976 RVA: 0x00063A6F File Offset: 0x00061C6F
			public static explicit operator ulong(Windows.BOOL value)
			{
				return (ulong)((long)value.Value);
			}

			// Token: 0x06001F29 RID: 7977 RVA: 0x00063A66 File Offset: 0x00061C66
			public static explicit operator Windows.BOOL([NativeInteger] UIntPtr value)
			{
				return new Windows.BOOL((int)value);
			}

			// Token: 0x06001F2A RID: 7978 RVA: 0x00063A78 File Offset: 0x00061C78
			[return: NativeInteger]
			public static explicit operator UIntPtr(Windows.BOOL value)
			{
				return (UIntPtr)((IntPtr)value.Value);
			}

			// Token: 0x06001F2B RID: 7979 RVA: 0x00063A94 File Offset: 0x00061C94
			[NullableContext(2)]
			public int CompareTo(object obj)
			{
				if (obj is Windows.BOOL)
				{
					Windows.BOOL @bool = (Windows.BOOL)obj;
					return this.CompareTo(@bool);
				}
				if (obj != null)
				{
					throw new ArgumentException("obj is not an instance of BOOL.");
				}
				return 1;
			}

			// Token: 0x06001F2C RID: 7980 RVA: 0x00063AC8 File Offset: 0x00061CC8
			public int CompareTo(Windows.BOOL other)
			{
				return this.Value.CompareTo(other.Value);
			}

			// Token: 0x06001F2D RID: 7981 RVA: 0x00063AEC File Offset: 0x00061CEC
			[NullableContext(2)]
			public override bool Equals(object obj)
			{
				if (obj is Windows.BOOL)
				{
					Windows.BOOL @bool = (Windows.BOOL)obj;
					return this.Equals(@bool);
				}
				return false;
			}

			// Token: 0x06001F2E RID: 7982 RVA: 0x00063B14 File Offset: 0x00061D14
			public bool Equals(Windows.BOOL other)
			{
				return this.Value.Equals(other.Value);
			}

			// Token: 0x06001F2F RID: 7983 RVA: 0x00063B38 File Offset: 0x00061D38
			public override int GetHashCode()
			{
				return this.Value.GetHashCode();
			}

			// Token: 0x06001F30 RID: 7984 RVA: 0x00063B54 File Offset: 0x00061D54
			[NullableContext(1)]
			public override string ToString()
			{
				return this.Value.ToString(null);
			}

			// Token: 0x06001F31 RID: 7985 RVA: 0x00063B70 File Offset: 0x00061D70
			[NullableContext(2)]
			[return: Nullable(1)]
			public string ToString(string format, IFormatProvider formatProvider)
			{
				return this.Value.ToString(format, formatProvider);
			}

			// Token: 0x04001577 RID: 5495
			public readonly int Value;
		}

		// Token: 0x020005D3 RID: 1491
		public readonly struct HANDLE : IComparable, IComparable<Windows.HANDLE>, IEquatable<Windows.HANDLE>, IFormattable
		{
			// Token: 0x06001F32 RID: 7986 RVA: 0x00063B8D File Offset: 0x00061D8D
			public unsafe HANDLE(void* value)
			{
				this.Value = value;
			}

			// Token: 0x17000719 RID: 1817
			// (get) Token: 0x06001F33 RID: 7987 RVA: 0x00063B96 File Offset: 0x00061D96
			public static Windows.HANDLE INVALID_VALUE
			{
				get
				{
					return new Windows.HANDLE(-1);
				}
			}

			// Token: 0x1700071A RID: 1818
			// (get) Token: 0x06001F34 RID: 7988 RVA: 0x00063B9F File Offset: 0x00061D9F
			public static Windows.HANDLE NULL
			{
				get
				{
					return new Windows.HANDLE(null);
				}
			}

			// Token: 0x06001F35 RID: 7989 RVA: 0x00063BA8 File Offset: 0x00061DA8
			public static bool operator ==(Windows.HANDLE left, Windows.HANDLE right)
			{
				return left.Value == right.Value;
			}

			// Token: 0x06001F36 RID: 7990 RVA: 0x00063BB8 File Offset: 0x00061DB8
			public static bool operator !=(Windows.HANDLE left, Windows.HANDLE right)
			{
				return left.Value != right.Value;
			}

			// Token: 0x06001F37 RID: 7991 RVA: 0x00063BCB File Offset: 0x00061DCB
			public static bool operator <(Windows.HANDLE left, Windows.HANDLE right)
			{
				return left.Value < right.Value;
			}

			// Token: 0x06001F38 RID: 7992 RVA: 0x00063BDB File Offset: 0x00061DDB
			public static bool operator <=(Windows.HANDLE left, Windows.HANDLE right)
			{
				return left.Value == right.Value;
			}

			// Token: 0x06001F39 RID: 7993 RVA: 0x00063BEE File Offset: 0x00061DEE
			public static bool operator >(Windows.HANDLE left, Windows.HANDLE right)
			{
				return left.Value != right.Value;
			}

			// Token: 0x06001F3A RID: 7994 RVA: 0x00063BFE File Offset: 0x00061DFE
			public static bool operator >=(Windows.HANDLE left, Windows.HANDLE right)
			{
				return left.Value >= right.Value;
			}

			// Token: 0x06001F3B RID: 7995 RVA: 0x00063C11 File Offset: 0x00061E11
			public unsafe static explicit operator Windows.HANDLE(void* value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06001F3C RID: 7996 RVA: 0x00063C19 File Offset: 0x00061E19
			public unsafe static implicit operator void*(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06001F3D RID: 7997 RVA: 0x00063C21 File Offset: 0x00061E21
			public static explicit operator Windows.HANDLE(byte value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06001F3E RID: 7998 RVA: 0x00063C2A File Offset: 0x00061E2A
			public static explicit operator byte(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06001F3F RID: 7999 RVA: 0x00063C33 File Offset: 0x00061E33
			public static explicit operator Windows.HANDLE(short value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06001F40 RID: 8000 RVA: 0x00063C3C File Offset: 0x00061E3C
			public static explicit operator short(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06001F41 RID: 8001 RVA: 0x00063C33 File Offset: 0x00061E33
			public static explicit operator Windows.HANDLE(int value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06001F42 RID: 8002 RVA: 0x00063C45 File Offset: 0x00061E45
			public static explicit operator int(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06001F43 RID: 8003 RVA: 0x00063C21 File Offset: 0x00061E21
			public static explicit operator Windows.HANDLE(long value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06001F44 RID: 8004 RVA: 0x00063C4E File Offset: 0x00061E4E
			public static explicit operator long(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06001F45 RID: 8005 RVA: 0x00063C11 File Offset: 0x00061E11
			public static explicit operator Windows.HANDLE([NativeInteger] IntPtr value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06001F46 RID: 8006 RVA: 0x00063C19 File Offset: 0x00061E19
			[return: NativeInteger]
			public static implicit operator IntPtr(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06001F47 RID: 8007 RVA: 0x00063C33 File Offset: 0x00061E33
			public static explicit operator Windows.HANDLE(sbyte value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06001F48 RID: 8008 RVA: 0x00063C57 File Offset: 0x00061E57
			public static explicit operator sbyte(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06001F49 RID: 8009 RVA: 0x00063C21 File Offset: 0x00061E21
			public static explicit operator Windows.HANDLE(ushort value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06001F4A RID: 8010 RVA: 0x00063C60 File Offset: 0x00061E60
			public static explicit operator ushort(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06001F4B RID: 8011 RVA: 0x00063C21 File Offset: 0x00061E21
			public static explicit operator Windows.HANDLE(uint value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06001F4C RID: 8012 RVA: 0x00063C69 File Offset: 0x00061E69
			public static explicit operator uint(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06001F4D RID: 8013 RVA: 0x00063C21 File Offset: 0x00061E21
			public static explicit operator Windows.HANDLE(ulong value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06001F4E RID: 8014 RVA: 0x00063C4E File Offset: 0x00061E4E
			public static explicit operator ulong(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06001F4F RID: 8015 RVA: 0x00063C11 File Offset: 0x00061E11
			public static explicit operator Windows.HANDLE([NativeInteger] UIntPtr value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06001F50 RID: 8016 RVA: 0x00063C19 File Offset: 0x00061E19
			[return: NativeInteger]
			public static implicit operator UIntPtr(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06001F51 RID: 8017 RVA: 0x00063C74 File Offset: 0x00061E74
			[NullableContext(2)]
			public int CompareTo(object obj)
			{
				if (obj is Windows.HANDLE)
				{
					Windows.HANDLE handle = (Windows.HANDLE)obj;
					return this.CompareTo(handle);
				}
				if (obj != null)
				{
					throw new ArgumentException("obj is not an instance of HANDLE.");
				}
				return 1;
			}

			// Token: 0x06001F52 RID: 8018 RVA: 0x00063CA8 File Offset: 0x00061EA8
			public int CompareTo(Windows.HANDLE other)
			{
				if (sizeof(IntPtr) != 4)
				{
					return this.Value.CompareTo(other.Value);
				}
				return this.Value.CompareTo(other.Value);
			}

			// Token: 0x06001F53 RID: 8019 RVA: 0x00063CEC File Offset: 0x00061EEC
			[NullableContext(2)]
			public override bool Equals(object obj)
			{
				if (obj is Windows.HANDLE)
				{
					Windows.HANDLE handle = (Windows.HANDLE)obj;
					return this.Equals(handle);
				}
				return false;
			}

			// Token: 0x06001F54 RID: 8020 RVA: 0x00063D14 File Offset: 0x00061F14
			public bool Equals(Windows.HANDLE other)
			{
				return this.Value.Equals(other.Value);
			}

			// Token: 0x06001F55 RID: 8021 RVA: 0x00063D3C File Offset: 0x00061F3C
			public override int GetHashCode()
			{
				return this.Value.GetHashCode();
			}

			// Token: 0x06001F56 RID: 8022 RVA: 0x00063D58 File Offset: 0x00061F58
			[NullableContext(1)]
			public override string ToString()
			{
				if (sizeof(UIntPtr) != 4)
				{
					return this.Value.ToString("X16", null);
				}
				return this.Value.ToString("X8", null);
			}

			// Token: 0x06001F57 RID: 8023 RVA: 0x00063D9C File Offset: 0x00061F9C
			[NullableContext(2)]
			[return: Nullable(1)]
			public string ToString(string format, IFormatProvider formatProvider)
			{
				if (sizeof(IntPtr) != 4)
				{
					return this.Value.ToString(format, formatProvider);
				}
				return this.Value.ToString(format, formatProvider);
			}

			// Token: 0x04001578 RID: 5496
			public unsafe readonly void* Value;
		}

		// Token: 0x020005D4 RID: 1492
		public struct CFG_CALL_TARGET_INFO
		{
			// Token: 0x04001579 RID: 5497
			[NativeInteger]
			public UIntPtr Offset;

			// Token: 0x0400157A RID: 5498
			[NativeInteger]
			public UIntPtr Flags;
		}
	}
}
