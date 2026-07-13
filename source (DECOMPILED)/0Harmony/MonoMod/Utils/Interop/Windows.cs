using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MonoMod.Utils.Interop
{
	// Token: 0x020008C1 RID: 2241
	internal static class Windows
	{
		// Token: 0x06002E09 RID: 11785
		[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
		[DllImport("kernel32", ExactSpelling = true)]
		public unsafe static extern void GetSystemInfo(Windows.SYSTEM_INFO* lpSystemInfo);

		// Token: 0x06002E0A RID: 11786
		[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
		[DllImport("kernel32", ExactSpelling = true)]
		public unsafe static extern Windows.HMODULE GetModuleHandleW(ushort* lpModuleName);

		// Token: 0x06002E0B RID: 11787
		[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
		[DllImport("kernel32", ExactSpelling = true)]
		public unsafe static extern IntPtr GetProcAddress(Windows.HMODULE hModule, sbyte* lpProcName);

		// Token: 0x06002E0C RID: 11788
		[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
		[DllImport("kernel32", ExactSpelling = true)]
		public unsafe static extern Windows.HMODULE LoadLibraryW(ushort* lpLibFileName);

		// Token: 0x06002E0D RID: 11789
		[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
		[DllImport("kernel32", ExactSpelling = true)]
		public static extern Windows.BOOL FreeLibrary(Windows.HMODULE hLibModule);

		// Token: 0x06002E0E RID: 11790
		[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
		[DllImport("kernel32", ExactSpelling = true)]
		public static extern uint GetLastError();

		// Token: 0x04003AE7 RID: 15079
		public const int PROCESSOR_ARCHITECTURE_INTEL = 0;

		// Token: 0x04003AE8 RID: 15080
		public const int PROCESSOR_ARCHITECTURE_MIPS = 1;

		// Token: 0x04003AE9 RID: 15081
		public const int PROCESSOR_ARCHITECTURE_ALPHA = 2;

		// Token: 0x04003AEA RID: 15082
		public const int PROCESSOR_ARCHITECTURE_PPC = 3;

		// Token: 0x04003AEB RID: 15083
		public const int PROCESSOR_ARCHITECTURE_SHX = 4;

		// Token: 0x04003AEC RID: 15084
		public const int PROCESSOR_ARCHITECTURE_ARM = 5;

		// Token: 0x04003AED RID: 15085
		public const int PROCESSOR_ARCHITECTURE_IA64 = 6;

		// Token: 0x04003AEE RID: 15086
		public const int PROCESSOR_ARCHITECTURE_ALPHA64 = 7;

		// Token: 0x04003AEF RID: 15087
		public const int PROCESSOR_ARCHITECTURE_MSIL = 8;

		// Token: 0x04003AF0 RID: 15088
		public const int PROCESSOR_ARCHITECTURE_AMD64 = 9;

		// Token: 0x04003AF1 RID: 15089
		public const int PROCESSOR_ARCHITECTURE_IA32_ON_WIN64 = 10;

		// Token: 0x04003AF2 RID: 15090
		public const int PROCESSOR_ARCHITECTURE_NEUTRAL = 11;

		// Token: 0x04003AF3 RID: 15091
		public const int PROCESSOR_ARCHITECTURE_ARM64 = 12;

		// Token: 0x04003AF4 RID: 15092
		public const int PROCESSOR_ARCHITECTURE_ARM32_ON_WIN64 = 13;

		// Token: 0x04003AF5 RID: 15093
		public const int PROCESSOR_ARCHITECTURE_IA32_ON_ARM64 = 14;

		// Token: 0x04003AF6 RID: 15094
		public const int PROCESSOR_ARCHITECTURE_UNKNOWN = 65535;

		// Token: 0x020008C2 RID: 2242
		[Conditional("NEVER")]
		[AttributeUsage(AttributeTargets.All)]
		private sealed class SetsLastSystemErrorAttribute : Attribute
		{
		}

		// Token: 0x020008C3 RID: 2243
		[Conditional("NEVER")]
		[AttributeUsage(AttributeTargets.All)]
		private sealed class NativeTypeNameAttribute : Attribute
		{
			// Token: 0x06002E10 RID: 11792 RVA: 0x00002057 File Offset: 0x00000257
			[NullableContext(1)]
			public NativeTypeNameAttribute(string x)
			{
			}
		}

		// Token: 0x020008C4 RID: 2244
		public struct SYSTEM_INFO
		{
			// Token: 0x17000825 RID: 2085
			// (get) Token: 0x06002E11 RID: 11793 RVA: 0x000A0A34 File Offset: 0x0009EC34
			[UnscopedRef]
			public ref uint dwOemId
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return ref this.Anonymous.dwOemId;
				}
			}

			// Token: 0x17000826 RID: 2086
			// (get) Token: 0x06002E12 RID: 11794 RVA: 0x000A0A41 File Offset: 0x0009EC41
			[UnscopedRef]
			public ref ushort wProcessorArchitecture
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return ref this.Anonymous.Anonymous.wProcessorArchitecture;
				}
			}

			// Token: 0x17000827 RID: 2087
			// (get) Token: 0x06002E13 RID: 11795 RVA: 0x000A0A53 File Offset: 0x0009EC53
			[UnscopedRef]
			public ref ushort wReserved
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return ref this.Anonymous.Anonymous.wReserved;
				}
			}

			// Token: 0x04003AF7 RID: 15095
			public Windows.SYSTEM_INFO._Anonymous_e__Union Anonymous;

			// Token: 0x04003AF8 RID: 15096
			public uint dwPageSize;

			// Token: 0x04003AF9 RID: 15097
			public unsafe void* lpMinimumApplicationAddress;

			// Token: 0x04003AFA RID: 15098
			public unsafe void* lpMaximumApplicationAddress;

			// Token: 0x04003AFB RID: 15099
			[NativeInteger]
			public UIntPtr dwActiveProcessorMask;

			// Token: 0x04003AFC RID: 15100
			public uint dwNumberOfProcessors;

			// Token: 0x04003AFD RID: 15101
			public uint dwProcessorType;

			// Token: 0x04003AFE RID: 15102
			public uint dwAllocationGranularity;

			// Token: 0x04003AFF RID: 15103
			public ushort wProcessorLevel;

			// Token: 0x04003B00 RID: 15104
			public ushort wProcessorRevision;

			// Token: 0x020008C5 RID: 2245
			[StructLayout(LayoutKind.Explicit)]
			public struct _Anonymous_e__Union
			{
				// Token: 0x04003B01 RID: 15105
				[FieldOffset(0)]
				public uint dwOemId;

				// Token: 0x04003B02 RID: 15106
				[FieldOffset(0)]
				public Windows.SYSTEM_INFO._Anonymous_e__Union._Anonymous_e__Struct Anonymous;

				// Token: 0x020008C6 RID: 2246
				public struct _Anonymous_e__Struct
				{
					// Token: 0x04003B03 RID: 15107
					public ushort wProcessorArchitecture;

					// Token: 0x04003B04 RID: 15108
					public ushort wReserved;
				}
			}
		}

		// Token: 0x020008C7 RID: 2247
		public readonly struct BOOL : IComparable, IComparable<Windows.BOOL>, IEquatable<Windows.BOOL>, IFormattable
		{
			// Token: 0x06002E14 RID: 11796 RVA: 0x000A0A65 File Offset: 0x0009EC65
			public BOOL(int value)
			{
				this.Value = value;
			}

			// Token: 0x17000828 RID: 2088
			// (get) Token: 0x06002E15 RID: 11797 RVA: 0x000A0A6E File Offset: 0x0009EC6E
			public static Windows.BOOL FALSE
			{
				get
				{
					return new Windows.BOOL(0);
				}
			}

			// Token: 0x17000829 RID: 2089
			// (get) Token: 0x06002E16 RID: 11798 RVA: 0x000A0A76 File Offset: 0x0009EC76
			public static Windows.BOOL TRUE
			{
				get
				{
					return new Windows.BOOL(1);
				}
			}

			// Token: 0x06002E17 RID: 11799 RVA: 0x000A0A7E File Offset: 0x0009EC7E
			public static bool operator ==(Windows.BOOL left, Windows.BOOL right)
			{
				return left.Value == right.Value;
			}

			// Token: 0x06002E18 RID: 11800 RVA: 0x000A0A8E File Offset: 0x0009EC8E
			public static bool operator !=(Windows.BOOL left, Windows.BOOL right)
			{
				return left.Value != right.Value;
			}

			// Token: 0x06002E19 RID: 11801 RVA: 0x000A0AA1 File Offset: 0x0009ECA1
			public static bool operator <(Windows.BOOL left, Windows.BOOL right)
			{
				return left.Value < right.Value;
			}

			// Token: 0x06002E1A RID: 11802 RVA: 0x000A0AB1 File Offset: 0x0009ECB1
			public static bool operator <=(Windows.BOOL left, Windows.BOOL right)
			{
				return left.Value <= right.Value;
			}

			// Token: 0x06002E1B RID: 11803 RVA: 0x000A0AC4 File Offset: 0x0009ECC4
			public static bool operator >(Windows.BOOL left, Windows.BOOL right)
			{
				return left.Value > right.Value;
			}

			// Token: 0x06002E1C RID: 11804 RVA: 0x000A0AD4 File Offset: 0x0009ECD4
			public static bool operator >=(Windows.BOOL left, Windows.BOOL right)
			{
				return left.Value >= right.Value;
			}

			// Token: 0x06002E1D RID: 11805 RVA: 0x000A0AE7 File Offset: 0x0009ECE7
			public static implicit operator bool(Windows.BOOL value)
			{
				return value.Value != 0;
			}

			// Token: 0x06002E1E RID: 11806 RVA: 0x000A0AF2 File Offset: 0x0009ECF2
			public static implicit operator Windows.BOOL(bool value)
			{
				return new Windows.BOOL((value > false) ? 1 : 0);
			}

			// Token: 0x06002E1F RID: 11807 RVA: 0x000A0AFD File Offset: 0x0009ECFD
			public static bool operator false(Windows.BOOL value)
			{
				return value.Value == 0;
			}

			// Token: 0x06002E20 RID: 11808 RVA: 0x000A0AE7 File Offset: 0x0009ECE7
			public static bool operator true(Windows.BOOL value)
			{
				return value.Value != 0;
			}

			// Token: 0x06002E21 RID: 11809 RVA: 0x000A0B08 File Offset: 0x0009ED08
			public static implicit operator Windows.BOOL(byte value)
			{
				return new Windows.BOOL((int)value);
			}

			// Token: 0x06002E22 RID: 11810 RVA: 0x000A0B10 File Offset: 0x0009ED10
			public static explicit operator byte(Windows.BOOL value)
			{
				return (byte)value.Value;
			}

			// Token: 0x06002E23 RID: 11811 RVA: 0x000A0B08 File Offset: 0x0009ED08
			public static implicit operator Windows.BOOL(short value)
			{
				return new Windows.BOOL((int)value);
			}

			// Token: 0x06002E24 RID: 11812 RVA: 0x000A0B19 File Offset: 0x0009ED19
			public static explicit operator short(Windows.BOOL value)
			{
				return (short)value.Value;
			}

			// Token: 0x06002E25 RID: 11813 RVA: 0x000A0B08 File Offset: 0x0009ED08
			public static implicit operator Windows.BOOL(int value)
			{
				return new Windows.BOOL(value);
			}

			// Token: 0x06002E26 RID: 11814 RVA: 0x000A0B22 File Offset: 0x0009ED22
			public static implicit operator int(Windows.BOOL value)
			{
				return value.Value;
			}

			// Token: 0x06002E27 RID: 11815 RVA: 0x000A0B2A File Offset: 0x0009ED2A
			public static explicit operator Windows.BOOL(long value)
			{
				return new Windows.BOOL((int)value);
			}

			// Token: 0x06002E28 RID: 11816 RVA: 0x000A0B33 File Offset: 0x0009ED33
			public static implicit operator long(Windows.BOOL value)
			{
				return (long)value.Value;
			}

			// Token: 0x06002E29 RID: 11817 RVA: 0x000A0B2A File Offset: 0x0009ED2A
			public static explicit operator Windows.BOOL([NativeInteger] IntPtr value)
			{
				return new Windows.BOOL((int)value);
			}

			// Token: 0x06002E2A RID: 11818 RVA: 0x000A0B3C File Offset: 0x0009ED3C
			[return: NativeInteger]
			public static implicit operator IntPtr(Windows.BOOL value)
			{
				return (IntPtr)value.Value;
			}

			// Token: 0x06002E2B RID: 11819 RVA: 0x000A0B08 File Offset: 0x0009ED08
			public static implicit operator Windows.BOOL(sbyte value)
			{
				return new Windows.BOOL((int)value);
			}

			// Token: 0x06002E2C RID: 11820 RVA: 0x000A0B45 File Offset: 0x0009ED45
			public static explicit operator sbyte(Windows.BOOL value)
			{
				return (sbyte)value.Value;
			}

			// Token: 0x06002E2D RID: 11821 RVA: 0x000A0B08 File Offset: 0x0009ED08
			public static implicit operator Windows.BOOL(ushort value)
			{
				return new Windows.BOOL((int)value);
			}

			// Token: 0x06002E2E RID: 11822 RVA: 0x000A0B4E File Offset: 0x0009ED4E
			public static explicit operator ushort(Windows.BOOL value)
			{
				return (ushort)value.Value;
			}

			// Token: 0x06002E2F RID: 11823 RVA: 0x000A0B08 File Offset: 0x0009ED08
			public static explicit operator Windows.BOOL(uint value)
			{
				return new Windows.BOOL((int)value);
			}

			// Token: 0x06002E30 RID: 11824 RVA: 0x000A0B22 File Offset: 0x0009ED22
			public static explicit operator uint(Windows.BOOL value)
			{
				return (uint)value.Value;
			}

			// Token: 0x06002E31 RID: 11825 RVA: 0x000A0B2A File Offset: 0x0009ED2A
			public static explicit operator Windows.BOOL(ulong value)
			{
				return new Windows.BOOL((int)value);
			}

			// Token: 0x06002E32 RID: 11826 RVA: 0x000A0B33 File Offset: 0x0009ED33
			public static explicit operator ulong(Windows.BOOL value)
			{
				return (ulong)((long)value.Value);
			}

			// Token: 0x06002E33 RID: 11827 RVA: 0x000A0B2A File Offset: 0x0009ED2A
			public static explicit operator Windows.BOOL([NativeInteger] UIntPtr value)
			{
				return new Windows.BOOL((int)value);
			}

			// Token: 0x06002E34 RID: 11828 RVA: 0x000A0B3C File Offset: 0x0009ED3C
			[return: NativeInteger]
			public static explicit operator UIntPtr(Windows.BOOL value)
			{
				return (UIntPtr)((IntPtr)value.Value);
			}

			// Token: 0x06002E35 RID: 11829 RVA: 0x000A0B58 File Offset: 0x0009ED58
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

			// Token: 0x06002E36 RID: 11830 RVA: 0x000A0B8C File Offset: 0x0009ED8C
			public int CompareTo(Windows.BOOL other)
			{
				return this.Value.CompareTo(other.Value);
			}

			// Token: 0x06002E37 RID: 11831 RVA: 0x000A0BB0 File Offset: 0x0009EDB0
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

			// Token: 0x06002E38 RID: 11832 RVA: 0x000A0BD8 File Offset: 0x0009EDD8
			public bool Equals(Windows.BOOL other)
			{
				return this.Value.Equals(other.Value);
			}

			// Token: 0x06002E39 RID: 11833 RVA: 0x000A0BFC File Offset: 0x0009EDFC
			public override int GetHashCode()
			{
				return this.Value.GetHashCode();
			}

			// Token: 0x06002E3A RID: 11834 RVA: 0x000A0C18 File Offset: 0x0009EE18
			[NullableContext(1)]
			public override string ToString()
			{
				return this.Value.ToString(null);
			}

			// Token: 0x06002E3B RID: 11835 RVA: 0x000A0C34 File Offset: 0x0009EE34
			[NullableContext(2)]
			[return: Nullable(1)]
			public string ToString(string format, IFormatProvider formatProvider)
			{
				return this.Value.ToString(format, formatProvider);
			}

			// Token: 0x04003B05 RID: 15109
			public readonly int Value;
		}

		// Token: 0x020008C8 RID: 2248
		public readonly struct HANDLE : IComparable, IComparable<Windows.HANDLE>, IEquatable<Windows.HANDLE>, IFormattable
		{
			// Token: 0x06002E3C RID: 11836 RVA: 0x000A0C51 File Offset: 0x0009EE51
			public unsafe HANDLE(void* value)
			{
				this.Value = value;
			}

			// Token: 0x1700082A RID: 2090
			// (get) Token: 0x06002E3D RID: 11837 RVA: 0x000A0C5A File Offset: 0x0009EE5A
			public static Windows.HANDLE INVALID_VALUE
			{
				get
				{
					return new Windows.HANDLE(-1);
				}
			}

			// Token: 0x1700082B RID: 2091
			// (get) Token: 0x06002E3E RID: 11838 RVA: 0x000A0C63 File Offset: 0x0009EE63
			public static Windows.HANDLE NULL
			{
				get
				{
					return new Windows.HANDLE(null);
				}
			}

			// Token: 0x06002E3F RID: 11839 RVA: 0x000A0C6C File Offset: 0x0009EE6C
			public static bool operator ==(Windows.HANDLE left, Windows.HANDLE right)
			{
				return left.Value == right.Value;
			}

			// Token: 0x06002E40 RID: 11840 RVA: 0x000A0C7C File Offset: 0x0009EE7C
			public static bool operator !=(Windows.HANDLE left, Windows.HANDLE right)
			{
				return left.Value != right.Value;
			}

			// Token: 0x06002E41 RID: 11841 RVA: 0x000A0C8F File Offset: 0x0009EE8F
			public static bool operator <(Windows.HANDLE left, Windows.HANDLE right)
			{
				return left.Value < right.Value;
			}

			// Token: 0x06002E42 RID: 11842 RVA: 0x000A0C9F File Offset: 0x0009EE9F
			public static bool operator <=(Windows.HANDLE left, Windows.HANDLE right)
			{
				return left.Value == right.Value;
			}

			// Token: 0x06002E43 RID: 11843 RVA: 0x000A0CB2 File Offset: 0x0009EEB2
			public static bool operator >(Windows.HANDLE left, Windows.HANDLE right)
			{
				return left.Value != right.Value;
			}

			// Token: 0x06002E44 RID: 11844 RVA: 0x000A0CC2 File Offset: 0x0009EEC2
			public static bool operator >=(Windows.HANDLE left, Windows.HANDLE right)
			{
				return left.Value >= right.Value;
			}

			// Token: 0x06002E45 RID: 11845 RVA: 0x000A0CD5 File Offset: 0x0009EED5
			public unsafe static explicit operator Windows.HANDLE(void* value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06002E46 RID: 11846 RVA: 0x000A0CDD File Offset: 0x0009EEDD
			public unsafe static implicit operator void*(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06002E47 RID: 11847 RVA: 0x000A0CE5 File Offset: 0x0009EEE5
			public static explicit operator Windows.HANDLE(byte value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06002E48 RID: 11848 RVA: 0x000A0CEE File Offset: 0x0009EEEE
			public static explicit operator byte(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06002E49 RID: 11849 RVA: 0x000A0CF7 File Offset: 0x0009EEF7
			public static explicit operator Windows.HANDLE(short value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06002E4A RID: 11850 RVA: 0x000A0D00 File Offset: 0x0009EF00
			public static explicit operator short(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06002E4B RID: 11851 RVA: 0x000A0CF7 File Offset: 0x0009EEF7
			public static explicit operator Windows.HANDLE(int value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06002E4C RID: 11852 RVA: 0x000A0D09 File Offset: 0x0009EF09
			public static explicit operator int(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06002E4D RID: 11853 RVA: 0x000A0CE5 File Offset: 0x0009EEE5
			public static explicit operator Windows.HANDLE(long value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06002E4E RID: 11854 RVA: 0x000A0D12 File Offset: 0x0009EF12
			public static explicit operator long(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06002E4F RID: 11855 RVA: 0x000A0CD5 File Offset: 0x0009EED5
			public static explicit operator Windows.HANDLE([NativeInteger] IntPtr value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06002E50 RID: 11856 RVA: 0x000A0CDD File Offset: 0x0009EEDD
			[return: NativeInteger]
			public static implicit operator IntPtr(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06002E51 RID: 11857 RVA: 0x000A0CF7 File Offset: 0x0009EEF7
			public static explicit operator Windows.HANDLE(sbyte value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06002E52 RID: 11858 RVA: 0x000A0D1B File Offset: 0x0009EF1B
			public static explicit operator sbyte(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06002E53 RID: 11859 RVA: 0x000A0CE5 File Offset: 0x0009EEE5
			public static explicit operator Windows.HANDLE(ushort value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06002E54 RID: 11860 RVA: 0x000A0D24 File Offset: 0x0009EF24
			public static explicit operator ushort(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06002E55 RID: 11861 RVA: 0x000A0CE5 File Offset: 0x0009EEE5
			public static explicit operator Windows.HANDLE(uint value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06002E56 RID: 11862 RVA: 0x000A0D2D File Offset: 0x0009EF2D
			public static explicit operator uint(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06002E57 RID: 11863 RVA: 0x000A0CE5 File Offset: 0x0009EEE5
			public static explicit operator Windows.HANDLE(ulong value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06002E58 RID: 11864 RVA: 0x000A0D12 File Offset: 0x0009EF12
			public static explicit operator ulong(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06002E59 RID: 11865 RVA: 0x000A0CD5 File Offset: 0x0009EED5
			public static explicit operator Windows.HANDLE([NativeInteger] UIntPtr value)
			{
				return new Windows.HANDLE(value);
			}

			// Token: 0x06002E5A RID: 11866 RVA: 0x000A0CDD File Offset: 0x0009EEDD
			[return: NativeInteger]
			public static implicit operator UIntPtr(Windows.HANDLE value)
			{
				return value.Value;
			}

			// Token: 0x06002E5B RID: 11867 RVA: 0x000A0D38 File Offset: 0x0009EF38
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

			// Token: 0x06002E5C RID: 11868 RVA: 0x000A0D6C File Offset: 0x0009EF6C
			public int CompareTo(Windows.HANDLE other)
			{
				if (sizeof(IntPtr) != 4)
				{
					return this.Value.CompareTo(other.Value);
				}
				return this.Value.CompareTo(other.Value);
			}

			// Token: 0x06002E5D RID: 11869 RVA: 0x000A0DB0 File Offset: 0x0009EFB0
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

			// Token: 0x06002E5E RID: 11870 RVA: 0x000A0DD8 File Offset: 0x0009EFD8
			public bool Equals(Windows.HANDLE other)
			{
				return this.Value.Equals(other.Value);
			}

			// Token: 0x06002E5F RID: 11871 RVA: 0x000A0E00 File Offset: 0x0009F000
			public override int GetHashCode()
			{
				return this.Value.GetHashCode();
			}

			// Token: 0x06002E60 RID: 11872 RVA: 0x000A0E1C File Offset: 0x0009F01C
			[NullableContext(1)]
			public override string ToString()
			{
				if (sizeof(UIntPtr) != 4)
				{
					return this.Value.ToString("X16", null);
				}
				return this.Value.ToString("X8", null);
			}

			// Token: 0x06002E61 RID: 11873 RVA: 0x000A0E60 File Offset: 0x0009F060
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

			// Token: 0x04003B06 RID: 15110
			public unsafe readonly void* Value;
		}

		// Token: 0x020008C9 RID: 2249
		public readonly struct HMODULE : IComparable, IComparable<Windows.HMODULE>, IEquatable<Windows.HMODULE>, IFormattable
		{
			// Token: 0x06002E62 RID: 11874 RVA: 0x000A0E99 File Offset: 0x0009F099
			public unsafe HMODULE(void* value)
			{
				this.Value = value;
			}

			// Token: 0x1700082C RID: 2092
			// (get) Token: 0x06002E63 RID: 11875 RVA: 0x000A0EA2 File Offset: 0x0009F0A2
			public static Windows.HMODULE INVALID_VALUE
			{
				get
				{
					return new Windows.HMODULE(-1);
				}
			}

			// Token: 0x1700082D RID: 2093
			// (get) Token: 0x06002E64 RID: 11876 RVA: 0x000A0EAB File Offset: 0x0009F0AB
			public static Windows.HMODULE NULL
			{
				get
				{
					return new Windows.HMODULE(null);
				}
			}

			// Token: 0x06002E65 RID: 11877 RVA: 0x000A0EB4 File Offset: 0x0009F0B4
			public static bool operator ==(Windows.HMODULE left, Windows.HMODULE right)
			{
				return left.Value == right.Value;
			}

			// Token: 0x06002E66 RID: 11878 RVA: 0x000A0EC4 File Offset: 0x0009F0C4
			public static bool operator !=(Windows.HMODULE left, Windows.HMODULE right)
			{
				return left.Value != right.Value;
			}

			// Token: 0x06002E67 RID: 11879 RVA: 0x000A0ED7 File Offset: 0x0009F0D7
			public static bool operator <(Windows.HMODULE left, Windows.HMODULE right)
			{
				return left.Value < right.Value;
			}

			// Token: 0x06002E68 RID: 11880 RVA: 0x000A0EE7 File Offset: 0x0009F0E7
			public static bool operator <=(Windows.HMODULE left, Windows.HMODULE right)
			{
				return left.Value == right.Value;
			}

			// Token: 0x06002E69 RID: 11881 RVA: 0x000A0EFA File Offset: 0x0009F0FA
			public static bool operator >(Windows.HMODULE left, Windows.HMODULE right)
			{
				return left.Value != right.Value;
			}

			// Token: 0x06002E6A RID: 11882 RVA: 0x000A0F0A File Offset: 0x0009F10A
			public static bool operator >=(Windows.HMODULE left, Windows.HMODULE right)
			{
				return left.Value >= right.Value;
			}

			// Token: 0x06002E6B RID: 11883 RVA: 0x000A0F1D File Offset: 0x0009F11D
			public unsafe static explicit operator Windows.HMODULE(void* value)
			{
				return new Windows.HMODULE(value);
			}

			// Token: 0x06002E6C RID: 11884 RVA: 0x000A0F25 File Offset: 0x0009F125
			public unsafe static implicit operator void*(Windows.HMODULE value)
			{
				return value.Value;
			}

			// Token: 0x06002E6D RID: 11885 RVA: 0x000A0F2D File Offset: 0x0009F12D
			public static explicit operator Windows.HMODULE(Windows.HANDLE value)
			{
				return new Windows.HMODULE(value);
			}

			// Token: 0x06002E6E RID: 11886 RVA: 0x000A0F3A File Offset: 0x0009F13A
			public static implicit operator Windows.HANDLE(Windows.HMODULE value)
			{
				return new Windows.HANDLE(value.Value);
			}

			// Token: 0x06002E6F RID: 11887 RVA: 0x000A0F47 File Offset: 0x0009F147
			public static explicit operator Windows.HMODULE(byte value)
			{
				return new Windows.HMODULE(value);
			}

			// Token: 0x06002E70 RID: 11888 RVA: 0x000A0F50 File Offset: 0x0009F150
			public static explicit operator byte(Windows.HMODULE value)
			{
				return value.Value;
			}

			// Token: 0x06002E71 RID: 11889 RVA: 0x000A0F59 File Offset: 0x0009F159
			public static explicit operator Windows.HMODULE(short value)
			{
				return new Windows.HMODULE(value);
			}

			// Token: 0x06002E72 RID: 11890 RVA: 0x000A0F62 File Offset: 0x0009F162
			public static explicit operator short(Windows.HMODULE value)
			{
				return value.Value;
			}

			// Token: 0x06002E73 RID: 11891 RVA: 0x000A0F59 File Offset: 0x0009F159
			public static explicit operator Windows.HMODULE(int value)
			{
				return new Windows.HMODULE(value);
			}

			// Token: 0x06002E74 RID: 11892 RVA: 0x000A0F6B File Offset: 0x0009F16B
			public static explicit operator int(Windows.HMODULE value)
			{
				return value.Value;
			}

			// Token: 0x06002E75 RID: 11893 RVA: 0x000A0F47 File Offset: 0x0009F147
			public static explicit operator Windows.HMODULE(long value)
			{
				return new Windows.HMODULE(value);
			}

			// Token: 0x06002E76 RID: 11894 RVA: 0x000A0F74 File Offset: 0x0009F174
			public static explicit operator long(Windows.HMODULE value)
			{
				return value.Value;
			}

			// Token: 0x06002E77 RID: 11895 RVA: 0x000A0F1D File Offset: 0x0009F11D
			public static explicit operator Windows.HMODULE([NativeInteger] IntPtr value)
			{
				return new Windows.HMODULE(value);
			}

			// Token: 0x06002E78 RID: 11896 RVA: 0x000A0F25 File Offset: 0x0009F125
			[return: NativeInteger]
			public static implicit operator IntPtr(Windows.HMODULE value)
			{
				return value.Value;
			}

			// Token: 0x06002E79 RID: 11897 RVA: 0x000A0F59 File Offset: 0x0009F159
			public static explicit operator Windows.HMODULE(sbyte value)
			{
				return new Windows.HMODULE(value);
			}

			// Token: 0x06002E7A RID: 11898 RVA: 0x000A0F7D File Offset: 0x0009F17D
			public static explicit operator sbyte(Windows.HMODULE value)
			{
				return value.Value;
			}

			// Token: 0x06002E7B RID: 11899 RVA: 0x000A0F47 File Offset: 0x0009F147
			public static explicit operator Windows.HMODULE(ushort value)
			{
				return new Windows.HMODULE(value);
			}

			// Token: 0x06002E7C RID: 11900 RVA: 0x000A0F86 File Offset: 0x0009F186
			public static explicit operator ushort(Windows.HMODULE value)
			{
				return value.Value;
			}

			// Token: 0x06002E7D RID: 11901 RVA: 0x000A0F47 File Offset: 0x0009F147
			public static explicit operator Windows.HMODULE(uint value)
			{
				return new Windows.HMODULE(value);
			}

			// Token: 0x06002E7E RID: 11902 RVA: 0x000A0F8F File Offset: 0x0009F18F
			public static explicit operator uint(Windows.HMODULE value)
			{
				return value.Value;
			}

			// Token: 0x06002E7F RID: 11903 RVA: 0x000A0F47 File Offset: 0x0009F147
			public static explicit operator Windows.HMODULE(ulong value)
			{
				return new Windows.HMODULE(value);
			}

			// Token: 0x06002E80 RID: 11904 RVA: 0x000A0F74 File Offset: 0x0009F174
			public static explicit operator ulong(Windows.HMODULE value)
			{
				return value.Value;
			}

			// Token: 0x06002E81 RID: 11905 RVA: 0x000A0F1D File Offset: 0x0009F11D
			public static explicit operator Windows.HMODULE([NativeInteger] UIntPtr value)
			{
				return new Windows.HMODULE(value);
			}

			// Token: 0x06002E82 RID: 11906 RVA: 0x000A0F25 File Offset: 0x0009F125
			[return: NativeInteger]
			public static implicit operator UIntPtr(Windows.HMODULE value)
			{
				return value.Value;
			}

			// Token: 0x06002E83 RID: 11907 RVA: 0x000A0F98 File Offset: 0x0009F198
			[NullableContext(2)]
			public int CompareTo(object obj)
			{
				if (obj is Windows.HMODULE)
				{
					Windows.HMODULE hmodule = (Windows.HMODULE)obj;
					return this.CompareTo(hmodule);
				}
				if (obj != null)
				{
					throw new ArgumentException("obj is not an instance of HMODULE.");
				}
				return 1;
			}

			// Token: 0x06002E84 RID: 11908 RVA: 0x000A0FCC File Offset: 0x0009F1CC
			public int CompareTo(Windows.HMODULE other)
			{
				if (sizeof(IntPtr) != 4)
				{
					return this.Value.CompareTo(other.Value);
				}
				return this.Value.CompareTo(other.Value);
			}

			// Token: 0x06002E85 RID: 11909 RVA: 0x000A1010 File Offset: 0x0009F210
			[NullableContext(2)]
			public override bool Equals(object obj)
			{
				if (obj is Windows.HMODULE)
				{
					Windows.HMODULE hmodule = (Windows.HMODULE)obj;
					return this.Equals(hmodule);
				}
				return false;
			}

			// Token: 0x06002E86 RID: 11910 RVA: 0x000A1038 File Offset: 0x0009F238
			public bool Equals(Windows.HMODULE other)
			{
				return this.Value.Equals(other.Value);
			}

			// Token: 0x06002E87 RID: 11911 RVA: 0x000A1060 File Offset: 0x0009F260
			public override int GetHashCode()
			{
				return this.Value.GetHashCode();
			}

			// Token: 0x06002E88 RID: 11912 RVA: 0x000A107C File Offset: 0x0009F27C
			[NullableContext(1)]
			public override string ToString()
			{
				if (sizeof(UIntPtr) != 4)
				{
					return this.Value.ToString("X16", null);
				}
				return this.Value.ToString("X8", null);
			}

			// Token: 0x06002E89 RID: 11913 RVA: 0x000A10C0 File Offset: 0x0009F2C0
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

			// Token: 0x04003B07 RID: 15111
			public unsafe readonly void* Value;
		}
	}
}
