using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Numerics
{
	// Token: 0x02000467 RID: 1127
	internal static class BitOperations
	{
		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06001890 RID: 6288 RVA: 0x0005148E File Offset: 0x0004F68E
		private unsafe static global::System.ReadOnlySpan<byte> TrailingZeroCountDeBruijn
		{
			get
			{
				return new global::System.ReadOnlySpan<byte>((void*)(&<1c2fb156-e9ba-45cc-af54-d5335bdb59af><PrivateImplementationDetails>.3BF63951626584EB1653F9B8DBB590A5EE1EAE1135A904B9317C3773896DF076), 32);
			}
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06001891 RID: 6289 RVA: 0x0005149C File Offset: 0x0004F69C
		private unsafe static global::System.ReadOnlySpan<byte> Log2DeBruijn
		{
			get
			{
				return new global::System.ReadOnlySpan<byte>((void*)(&<1c2fb156-e9ba-45cc-af54-d5335bdb59af><PrivateImplementationDetails>.4BCD43D478B9229AB7A13406353712C7944B60348C36B4D0E6B789D10F697652), 32);
			}
		}

		// Token: 0x06001892 RID: 6290 RVA: 0x000514AA File Offset: 0x0004F6AA
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LeadingZeroCount(uint value)
		{
			if (value == 0U)
			{
				return 32;
			}
			return 31 ^ BitOperations.Log2SoftwareFallback(value);
		}

		// Token: 0x06001893 RID: 6291 RVA: 0x000514BC File Offset: 0x0004F6BC
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LeadingZeroCount(ulong value)
		{
			uint num = (uint)(value >> 32);
			if (num == 0U)
			{
				return 32 + BitOperations.LeadingZeroCount((uint)value);
			}
			return BitOperations.LeadingZeroCount(num);
		}

		// Token: 0x06001894 RID: 6292 RVA: 0x000514E3 File Offset: 0x0004F6E3
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Log2(uint value)
		{
			value |= 1U;
			return BitOperations.Log2SoftwareFallback(value);
		}

		// Token: 0x06001895 RID: 6293 RVA: 0x000514F0 File Offset: 0x0004F6F0
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Log2(ulong value)
		{
			value |= 1UL;
			uint num = (uint)(value >> 32);
			if (num == 0U)
			{
				return BitOperations.Log2((uint)value);
			}
			return 32 + BitOperations.Log2(num);
		}

		// Token: 0x06001896 RID: 6294 RVA: 0x00051520 File Offset: 0x0004F720
		private unsafe static int Log2SoftwareFallback(uint value)
		{
			value |= value >> 1;
			value |= value >> 2;
			value |= value >> 4;
			value |= value >> 8;
			value |= value >> 16;
			return (int)(*Unsafe.AddByteOffset<byte>(MemoryMarshal.GetReference<byte>(BitOperations.Log2DeBruijn), (IntPtr)((int)(value * 130329821U >> 27))));
		}

		// Token: 0x06001897 RID: 6295 RVA: 0x00051570 File Offset: 0x0004F770
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static int Log2Ceiling(uint value)
		{
			int num = BitOperations.Log2(value);
			if (BitOperations.PopCount(value) != 1)
			{
				num++;
			}
			return num;
		}

		// Token: 0x06001898 RID: 6296 RVA: 0x00051594 File Offset: 0x0004F794
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static int Log2Ceiling(ulong value)
		{
			int num = BitOperations.Log2(value);
			if (BitOperations.PopCount(value) != 1)
			{
				num++;
			}
			return num;
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x000515B6 File Offset: 0x0004F7B6
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int PopCount(uint value)
		{
			return BitOperations.<PopCount>g__SoftwareFallback|11_0(value);
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x000515BE File Offset: 0x0004F7BE
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int PopCount(ulong value)
		{
			if (IntPtr.Size == 8)
			{
				return BitOperations.PopCount((uint)value) + BitOperations.PopCount((uint)(value >> 32));
			}
			return BitOperations.<PopCount>g__SoftwareFallback|12_0(value);
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x000515E1 File Offset: 0x0004F7E1
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int TrailingZeroCount(int value)
		{
			return BitOperations.TrailingZeroCount((uint)value);
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x000515E9 File Offset: 0x0004F7E9
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static int TrailingZeroCount(uint value)
		{
			if (value == 0U)
			{
				return 32;
			}
			return (int)(*Unsafe.AddByteOffset<byte>(MemoryMarshal.GetReference<byte>(BitOperations.TrailingZeroCountDeBruijn), (IntPtr)((int)((value & -value) * 125613361U >> 27))));
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x00051613 File Offset: 0x0004F813
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int TrailingZeroCount(long value)
		{
			return BitOperations.TrailingZeroCount((ulong)value);
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x0005161C File Offset: 0x0004F81C
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int TrailingZeroCount(ulong value)
		{
			uint num = (uint)value;
			if (num == 0U)
			{
				return 32 + BitOperations.TrailingZeroCount((uint)(value >> 32));
			}
			return BitOperations.TrailingZeroCount(num);
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x00051643 File Offset: 0x0004F843
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint RotateLeft(uint value, int offset)
		{
			return (value << offset) | (value >> 32 - offset);
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x00051655 File Offset: 0x0004F855
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong RotateLeft(ulong value, int offset)
		{
			return (value << offset) | (value >> 64 - offset);
		}

		// Token: 0x060018A1 RID: 6305 RVA: 0x00051667 File Offset: 0x0004F867
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint RotateRight(uint value, int offset)
		{
			return (value >> offset) | (value << 32 - offset);
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x00051679 File Offset: 0x0004F879
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong RotateRight(ulong value, int offset)
		{
			return (value >> offset) | (value << 64 - offset);
		}

		// Token: 0x060018A3 RID: 6307 RVA: 0x0005168B File Offset: 0x0004F88B
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static uint ResetLowestSetBit(uint value)
		{
			return value & (value - 1U);
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x00051692 File Offset: 0x0004F892
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static uint ResetBit(uint value, int bitPos)
		{
			return value & ~(1U << bitPos);
		}

		// Token: 0x060018A5 RID: 6309 RVA: 0x0005169D File Offset: 0x0004F89D
		[CompilerGenerated]
		internal static int <PopCount>g__SoftwareFallback|11_0(uint value)
		{
			value -= (value >> 1) & 1431655765U;
			value = (value & 858993459U) + ((value >> 2) & 858993459U);
			value = ((value + (value >> 4)) & 252645135U) * 16843009U >> 24;
			return (int)value;
		}

		// Token: 0x060018A6 RID: 6310 RVA: 0x000516D8 File Offset: 0x0004F8D8
		[CompilerGenerated]
		internal static int <PopCount>g__SoftwareFallback|12_0(ulong value)
		{
			value -= (value >> 1) & 6148914691236517205UL;
			value = (value & 3689348814741910323UL) + ((value >> 2) & 3689348814741910323UL);
			value = ((value + (value >> 4)) & 1085102592571150095UL) * 72340172838076673UL >> 56;
			return (int)value;
		}
	}
}
