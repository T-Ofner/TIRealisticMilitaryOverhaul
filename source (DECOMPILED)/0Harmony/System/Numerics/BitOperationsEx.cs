using System;
using System.Runtime.CompilerServices;

namespace System.Numerics
{
	// Token: 0x02000468 RID: 1128
	internal static class BitOperationsEx
	{
		// Token: 0x060018A7 RID: 6311 RVA: 0x00051731 File Offset: 0x0004F931
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsPow2(int value)
		{
			return (value & (value - 1)) == 0 && value > 0;
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x00051740 File Offset: 0x0004F940
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsPow2(uint value)
		{
			return (value & (value - 1U)) == 0U && value > 0U;
		}

		// Token: 0x060018A9 RID: 6313 RVA: 0x0005174F File Offset: 0x0004F94F
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsPow2(long value)
		{
			return (value & (value - 1L)) == 0L && value > 0L;
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x00051760 File Offset: 0x0004F960
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsPow2(ulong value)
		{
			return (value & (value - 1UL)) == 0UL && value > 0UL;
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x00051771 File Offset: 0x0004F971
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsPow2([NativeInteger] IntPtr value)
		{
			return (value & (value - (IntPtr)1)) == 0 && value > (IntPtr)0;
		}

		// Token: 0x060018AC RID: 6316 RVA: 0x00051782 File Offset: 0x0004F982
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsPow2([NativeInteger] UIntPtr value)
		{
			return (value & (value - (UIntPtr)((IntPtr)1))) == 0 && value > (UIntPtr)((IntPtr)0);
		}

		// Token: 0x060018AD RID: 6317 RVA: 0x00051793 File Offset: 0x0004F993
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint RoundUpToPowerOf2(uint value)
		{
			value -= 1U;
			value |= value >> 1;
			value |= value >> 2;
			value |= value >> 4;
			value |= value >> 8;
			value |= value >> 16;
			return value + 1U;
		}

		// Token: 0x060018AE RID: 6318 RVA: 0x000517C1 File Offset: 0x0004F9C1
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong RoundUpToPowerOf2(ulong value)
		{
			value -= 1UL;
			value |= value >> 1;
			value |= value >> 2;
			value |= value >> 4;
			value |= value >> 8;
			value |= value >> 16;
			value |= value >> 32;
			return value + 1UL;
		}

		// Token: 0x060018AF RID: 6319 RVA: 0x000517F9 File Offset: 0x0004F9F9
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: NativeInteger]
		public static UIntPtr RoundUpToPowerOf2([NativeInteger] UIntPtr value)
		{
			if (IntPtr.Size == 8)
			{
				return (UIntPtr)BitOperationsEx.RoundUpToPowerOf2((ulong)value);
			}
			return (UIntPtr)BitOperationsEx.RoundUpToPowerOf2((uint)value);
		}

		// Token: 0x060018B0 RID: 6320 RVA: 0x00051814 File Offset: 0x0004FA14
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LeadingZeroCount(uint value)
		{
			return BitOperations.LeadingZeroCount(value);
		}

		// Token: 0x060018B1 RID: 6321 RVA: 0x0005181C File Offset: 0x0004FA1C
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LeadingZeroCount(ulong value)
		{
			return BitOperations.LeadingZeroCount(value);
		}

		// Token: 0x060018B2 RID: 6322 RVA: 0x00051824 File Offset: 0x0004FA24
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LeadingZeroCount([NativeInteger] UIntPtr value)
		{
			if (IntPtr.Size == 8)
			{
				return BitOperationsEx.LeadingZeroCount((ulong)value);
			}
			return BitOperationsEx.LeadingZeroCount((uint)value);
		}

		// Token: 0x060018B3 RID: 6323 RVA: 0x0005183D File Offset: 0x0004FA3D
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Log2(uint value)
		{
			return BitOperations.Log2(value);
		}

		// Token: 0x060018B4 RID: 6324 RVA: 0x00051845 File Offset: 0x0004FA45
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Log2(ulong value)
		{
			return BitOperations.Log2(value);
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x0005184D File Offset: 0x0004FA4D
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Log2([NativeInteger] UIntPtr value)
		{
			if (IntPtr.Size == 8)
			{
				return BitOperationsEx.Log2((ulong)value);
			}
			return BitOperationsEx.Log2((uint)value);
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x00051866 File Offset: 0x0004FA66
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int PopCount(uint value)
		{
			return BitOperations.PopCount(value);
		}

		// Token: 0x060018B7 RID: 6327 RVA: 0x0005186E File Offset: 0x0004FA6E
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int PopCount(ulong value)
		{
			return BitOperations.PopCount(value);
		}

		// Token: 0x060018B8 RID: 6328 RVA: 0x00051876 File Offset: 0x0004FA76
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int PopCount([NativeInteger] UIntPtr value)
		{
			if (IntPtr.Size == 8)
			{
				return BitOperationsEx.PopCount((ulong)value);
			}
			return BitOperationsEx.PopCount((uint)value);
		}

		// Token: 0x060018B9 RID: 6329 RVA: 0x0005188F File Offset: 0x0004FA8F
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int TrailingZeroCount(int value)
		{
			return BitOperations.TrailingZeroCount(value);
		}

		// Token: 0x060018BA RID: 6330 RVA: 0x000515E1 File Offset: 0x0004F7E1
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int TrailingZeroCount(uint value)
		{
			return BitOperations.TrailingZeroCount(value);
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x00051897 File Offset: 0x0004FA97
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int TrailingZeroCount(long value)
		{
			return BitOperations.TrailingZeroCount(value);
		}

		// Token: 0x060018BC RID: 6332 RVA: 0x00051613 File Offset: 0x0004F813
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int TrailingZeroCount(ulong value)
		{
			return BitOperations.TrailingZeroCount(value);
		}

		// Token: 0x060018BD RID: 6333 RVA: 0x0005189F File Offset: 0x0004FA9F
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int TrailingZeroCount([NativeInteger] IntPtr value)
		{
			if (IntPtr.Size == 8)
			{
				return BitOperationsEx.TrailingZeroCount((long)value);
			}
			return BitOperationsEx.TrailingZeroCount((int)value);
		}

		// Token: 0x060018BE RID: 6334 RVA: 0x000518B8 File Offset: 0x0004FAB8
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int TrailingZeroCount([NativeInteger] UIntPtr value)
		{
			if (IntPtr.Size == 8)
			{
				return BitOperationsEx.TrailingZeroCount((ulong)value);
			}
			return BitOperationsEx.TrailingZeroCount((uint)value);
		}

		// Token: 0x060018BF RID: 6335 RVA: 0x000518D1 File Offset: 0x0004FAD1
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint RotateLeft(uint value, int offset)
		{
			return BitOperations.RotateLeft(value, offset);
		}

		// Token: 0x060018C0 RID: 6336 RVA: 0x000518DA File Offset: 0x0004FADA
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong RotateLeft(ulong value, int offset)
		{
			return BitOperations.RotateLeft(value, offset);
		}

		// Token: 0x060018C1 RID: 6337 RVA: 0x000518E3 File Offset: 0x0004FAE3
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: NativeInteger]
		public static UIntPtr RotateLeft([NativeInteger] UIntPtr value, int offset)
		{
			if (IntPtr.Size == 8)
			{
				return (UIntPtr)BitOperationsEx.RotateLeft((ulong)value, offset);
			}
			return (UIntPtr)BitOperationsEx.RotateLeft((uint)value, offset);
		}

		// Token: 0x060018C2 RID: 6338 RVA: 0x00051900 File Offset: 0x0004FB00
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint RotateRight(uint value, int offset)
		{
			return BitOperations.RotateRight(value, offset);
		}

		// Token: 0x060018C3 RID: 6339 RVA: 0x00051909 File Offset: 0x0004FB09
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong RotateRight(ulong value, int offset)
		{
			return BitOperations.RotateRight(value, offset);
		}

		// Token: 0x060018C4 RID: 6340 RVA: 0x00051912 File Offset: 0x0004FB12
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: NativeInteger]
		public static UIntPtr RotateRight([NativeInteger] UIntPtr value, int offset)
		{
			if (IntPtr.Size == 8)
			{
				return (UIntPtr)BitOperationsEx.RotateRight((ulong)value, offset);
			}
			return (UIntPtr)BitOperationsEx.RotateRight((uint)value, offset);
		}
	}
}
