using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x0200044F RID: 1103
	internal static class MathEx
	{
		// Token: 0x06001755 RID: 5973 RVA: 0x0004AD1E File Offset: 0x00048F1E
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static byte Clamp(byte value, byte min, byte max)
		{
			if (min > max)
			{
				MathEx.ThrowMinMaxException<byte>(min, max);
			}
			if (value < min)
			{
				return min;
			}
			if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x06001756 RID: 5974 RVA: 0x0004AD38 File Offset: 0x00048F38
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static decimal Clamp(decimal value, decimal min, decimal max)
		{
			if (min > max)
			{
				MathEx.ThrowMinMaxException<decimal>(min, max);
			}
			if (value < min)
			{
				return min;
			}
			if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x06001757 RID: 5975 RVA: 0x0004AD61 File Offset: 0x00048F61
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static double Clamp(double value, double min, double max)
		{
			if (min > max)
			{
				MathEx.ThrowMinMaxException<double>(min, max);
			}
			if (value < min)
			{
				return min;
			}
			if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x06001758 RID: 5976 RVA: 0x0004AD7B File Offset: 0x00048F7B
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static short Clamp(short value, short min, short max)
		{
			if (min > max)
			{
				MathEx.ThrowMinMaxException<short>(min, max);
			}
			if (value < min)
			{
				return min;
			}
			if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x06001759 RID: 5977 RVA: 0x0004AD95 File Offset: 0x00048F95
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Clamp(int value, int min, int max)
		{
			if (min > max)
			{
				MathEx.ThrowMinMaxException<int>(min, max);
			}
			if (value < min)
			{
				return min;
			}
			if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x0600175A RID: 5978 RVA: 0x0004ADAF File Offset: 0x00048FAF
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long Clamp(long value, long min, long max)
		{
			if (min > max)
			{
				MathEx.ThrowMinMaxException<long>(min, max);
			}
			if (value < min)
			{
				return min;
			}
			if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x0600175B RID: 5979 RVA: 0x0004ADC9 File Offset: 0x00048FC9
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: NativeInteger]
		public static IntPtr Clamp([NativeInteger] IntPtr value, [NativeInteger] IntPtr min, [NativeInteger] IntPtr max)
		{
			if (min > max)
			{
				MathEx.ThrowMinMaxException<IntPtr>(min, max);
			}
			if (value < min)
			{
				return min;
			}
			if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x0600175C RID: 5980 RVA: 0x0004ADE3 File Offset: 0x00048FE3
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static sbyte Clamp(sbyte value, sbyte min, sbyte max)
		{
			if (min > max)
			{
				MathEx.ThrowMinMaxException<sbyte>(min, max);
			}
			if (value < min)
			{
				return min;
			}
			if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x0600175D RID: 5981 RVA: 0x0004ADFD File Offset: 0x00048FFD
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Clamp(float value, float min, float max)
		{
			if (min > max)
			{
				MathEx.ThrowMinMaxException<float>(min, max);
			}
			if (value < min)
			{
				return min;
			}
			if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x0600175E RID: 5982 RVA: 0x0004AE17 File Offset: 0x00049017
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ushort Clamp(ushort value, ushort min, ushort max)
		{
			if (min > max)
			{
				MathEx.ThrowMinMaxException<ushort>(min, max);
			}
			if (value < min)
			{
				return min;
			}
			if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x0600175F RID: 5983 RVA: 0x0004AE31 File Offset: 0x00049031
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint Clamp(uint value, uint min, uint max)
		{
			if (min > max)
			{
				MathEx.ThrowMinMaxException<uint>(min, max);
			}
			if (value < min)
			{
				return min;
			}
			if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x06001760 RID: 5984 RVA: 0x0004AE4B File Offset: 0x0004904B
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong Clamp(ulong value, ulong min, ulong max)
		{
			if (min > max)
			{
				MathEx.ThrowMinMaxException<ulong>(min, max);
			}
			if (value < min)
			{
				return min;
			}
			if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x06001761 RID: 5985 RVA: 0x0004AE65 File Offset: 0x00049065
		[CLSCompliant(false)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: NativeInteger]
		public static UIntPtr Clamp([NativeInteger] UIntPtr value, [NativeInteger] UIntPtr min, [NativeInteger] UIntPtr max)
		{
			if (min > max)
			{
				MathEx.ThrowMinMaxException<UIntPtr>(min, max);
			}
			if (value < min)
			{
				return min;
			}
			if (value > max)
			{
				return max;
			}
			return value;
		}

		// Token: 0x06001762 RID: 5986 RVA: 0x0004AE80 File Offset: 0x00049080
		[NullableContext(1)]
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		private static void ThrowMinMaxException<[Nullable(2)] T>(T min, T max)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 2);
			defaultInterpolatedStringHandler.AppendLiteral("Minimum ");
			defaultInterpolatedStringHandler.AppendFormatted<T>(min);
			defaultInterpolatedStringHandler.AppendLiteral(" is less than maximum ");
			defaultInterpolatedStringHandler.AppendFormatted<T>(max);
			throw new ArgumentException(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}
}
