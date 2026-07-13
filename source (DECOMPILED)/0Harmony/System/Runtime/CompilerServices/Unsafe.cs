using System;
using MonoMod.Backports.ILHelpers;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200048E RID: 1166
	[CLSCompliant(false)]
	internal static class Unsafe
	{
		// Token: 0x0600199E RID: 6558 RVA: 0x000543AE File Offset: 0x000525AE
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static T Read<T>(void* source)
		{
			return UnsafeRaw.Read<T>(source);
		}

		// Token: 0x0600199F RID: 6559 RVA: 0x000543B6 File Offset: 0x000525B6
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static T ReadUnaligned<T>(void* source)
		{
			return UnsafeRaw.ReadUnaligned<T>(source);
		}

		// Token: 0x060019A0 RID: 6560 RVA: 0x000543BE File Offset: 0x000525BE
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static T ReadUnaligned<T>(ref byte source)
		{
			return UnsafeRaw.ReadUnaligned<T>(ref source);
		}

		// Token: 0x060019A1 RID: 6561 RVA: 0x000543C6 File Offset: 0x000525C6
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void Write<T>(void* destination, T value)
		{
			UnsafeRaw.Write<T>(destination, value);
		}

		// Token: 0x060019A2 RID: 6562 RVA: 0x000543CF File Offset: 0x000525CF
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteUnaligned<T>(void* destination, T value)
		{
			UnsafeRaw.WriteUnaligned<T>(destination, value);
		}

		// Token: 0x060019A3 RID: 6563 RVA: 0x000543D8 File Offset: 0x000525D8
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void WriteUnaligned<T>(ref byte destination, T value)
		{
			UnsafeRaw.WriteUnaligned<T>(ref destination, value);
		}

		// Token: 0x060019A4 RID: 6564 RVA: 0x000543E1 File Offset: 0x000525E1
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void Copy<T>(void* destination, ref T source)
		{
			UnsafeRaw.Copy<T>(destination, ref source);
		}

		// Token: 0x060019A5 RID: 6565 RVA: 0x000543EA File Offset: 0x000525EA
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void Copy<T>(ref T destination, void* source)
		{
			UnsafeRaw.Copy<T>(ref destination, source);
		}

		// Token: 0x060019A6 RID: 6566 RVA: 0x000543F3 File Offset: 0x000525F3
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void* AsPointer<T>(ref T value)
		{
			return UnsafeRaw.AsPointer<T>(ref value);
		}

		// Token: 0x060019A7 RID: 6567 RVA: 0x000543FB File Offset: 0x000525FB
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SkipInit<T>(out T value)
		{
			UnsafeRaw.SkipInit<T>(out value);
		}

		// Token: 0x060019A8 RID: 6568 RVA: 0x00054403 File Offset: 0x00052603
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void CopyBlock(void* destination, void* source, uint byteCount)
		{
			UnsafeRaw.CopyBlock(destination, source, byteCount);
		}

		// Token: 0x060019A9 RID: 6569 RVA: 0x0005440D File Offset: 0x0005260D
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CopyBlock(ref byte destination, ref byte source, uint byteCount)
		{
			UnsafeRaw.CopyBlock(ref destination, ref source, byteCount);
		}

		// Token: 0x060019AA RID: 6570 RVA: 0x00054417 File Offset: 0x00052617
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void CopyBlockUnaligned(void* destination, void* source, uint byteCount)
		{
			UnsafeRaw.CopyBlockUnaligned(destination, source, byteCount);
		}

		// Token: 0x060019AB RID: 6571 RVA: 0x00054421 File Offset: 0x00052621
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CopyBlockUnaligned(ref byte destination, ref byte source, uint byteCount)
		{
			UnsafeRaw.CopyBlockUnaligned(ref destination, ref source, byteCount);
		}

		// Token: 0x060019AC RID: 6572 RVA: 0x0005442B File Offset: 0x0005262B
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void InitBlock(void* startAddress, byte value, uint byteCount)
		{
			UnsafeRaw.InitBlock(startAddress, value, byteCount);
		}

		// Token: 0x060019AD RID: 6573 RVA: 0x00054435 File Offset: 0x00052635
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void InitBlock(ref byte startAddress, byte value, uint byteCount)
		{
			UnsafeRaw.InitBlock(ref startAddress, value, byteCount);
		}

		// Token: 0x060019AE RID: 6574 RVA: 0x0005443F File Offset: 0x0005263F
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void InitBlockUnaligned(void* startAddress, byte value, uint byteCount)
		{
			UnsafeRaw.InitBlockUnaligned(startAddress, value, byteCount);
		}

		// Token: 0x060019AF RID: 6575 RVA: 0x00054449 File Offset: 0x00052649
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void InitBlockUnaligned(ref byte startAddress, byte value, uint byteCount)
		{
			UnsafeRaw.InitBlockUnaligned(ref startAddress, value, byteCount);
		}

		// Token: 0x060019B0 RID: 6576 RVA: 0x00054453 File Offset: 0x00052653
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static T As<T>(object o) where T : class
		{
			return UnsafeRaw.As<T>(o);
		}

		// Token: 0x060019B1 RID: 6577 RVA: 0x0005445B File Offset: 0x0005265B
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static ref T AsRef<T>(void* source)
		{
			return UnsafeRaw.AsRef<T>(source);
		}

		// Token: 0x060019B2 RID: 6578 RVA: 0x00054463 File Offset: 0x00052663
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T AsRef<T>(in T source)
		{
			return UnsafeRaw.AsRef<T>(in source);
		}

		// Token: 0x060019B3 RID: 6579 RVA: 0x0005446B File Offset: 0x0005266B
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref TTo As<TFrom, TTo>(ref TFrom source)
		{
			return UnsafeRaw.As<TFrom, TTo>(ref source);
		}

		// Token: 0x060019B4 RID: 6580 RVA: 0x00054473 File Offset: 0x00052673
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T Unbox<T>(object box) where T : struct
		{
			return UnsafeRaw.Unbox<T>(box);
		}

		// Token: 0x060019B5 RID: 6581 RVA: 0x0005447B File Offset: 0x0005267B
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T AddByteOffset<T>(ref T source, [NativeInteger] IntPtr byteOffset)
		{
			return UnsafeRaw.AddByteOffset<T>(ref source, byteOffset);
		}

		// Token: 0x060019B6 RID: 6582 RVA: 0x00054484 File Offset: 0x00052684
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T AddByteOffset<T>(ref T source, [NativeInteger] UIntPtr byteOffset)
		{
			return UnsafeRaw.AddByteOffset<T>(ref source, byteOffset);
		}

		// Token: 0x060019B7 RID: 6583 RVA: 0x0005448D File Offset: 0x0005268D
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T SubtractByteOffset<T>(ref T source, [NativeInteger] IntPtr byteOffset)
		{
			return UnsafeRaw.SubtractByteOffset<T>(ref source, byteOffset);
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x00054496 File Offset: 0x00052696
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T SubtractByteOffset<T>(ref T source, [NativeInteger] UIntPtr byteOffset)
		{
			return UnsafeRaw.SubtractByteOffset<T>(ref source, byteOffset);
		}

		// Token: 0x060019B9 RID: 6585 RVA: 0x0005449F File Offset: 0x0005269F
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: NativeInteger]
		public static IntPtr ByteOffset<T>(ref T origin, ref T target)
		{
			return UnsafeRaw.ByteOffset<T>(ref origin, ref target);
		}

		// Token: 0x060019BA RID: 6586 RVA: 0x000544A8 File Offset: 0x000526A8
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool AreSame<T>(ref T left, ref T right)
		{
			return UnsafeRaw.AreSame<T>(ref left, ref right);
		}

		// Token: 0x060019BB RID: 6587 RVA: 0x000544B1 File Offset: 0x000526B1
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsAddressGreaterThan<T>(ref T left, ref T right)
		{
			return UnsafeRaw.IsAddressGreaterThan<T>(ref left, ref right);
		}

		// Token: 0x060019BC RID: 6588 RVA: 0x000544BA File Offset: 0x000526BA
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsAddressLessThan<T>(ref T left, ref T right)
		{
			return UnsafeRaw.IsAddressLessThan<T>(ref left, ref right);
		}

		// Token: 0x060019BD RID: 6589 RVA: 0x000544C3 File Offset: 0x000526C3
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsNullRef<T>(ref T source)
		{
			return UnsafeRaw.IsNullRef<T>(ref source);
		}

		// Token: 0x060019BE RID: 6590 RVA: 0x000544CB File Offset: 0x000526CB
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T NullRef<T>()
		{
			return UnsafeRaw.NullRef<T>();
		}

		// Token: 0x060019BF RID: 6591 RVA: 0x000544D2 File Offset: 0x000526D2
		[NullableContext(2)]
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int SizeOf<T>()
		{
			return (int)Unsafe.PerTypeValues<T>.TypeSize;
		}

		// Token: 0x060019C0 RID: 6592 RVA: 0x000544DA File Offset: 0x000526DA
		[NullableContext(1)]
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T Add<[Nullable(2)] T>(ref T source, int elementOffset)
		{
			return UnsafeRaw.AddByteOffset<T>(ref source, (IntPtr)elementOffset * Unsafe.PerTypeValues<T>.TypeSize);
		}

		// Token: 0x060019C1 RID: 6593 RVA: 0x000544EA File Offset: 0x000526EA
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void* Add<[Nullable(2)] T>(void* source, int elementOffset)
		{
			return (void*)((byte*)source + (long)((IntPtr)elementOffset * Unsafe.PerTypeValues<T>.TypeSize));
		}

		// Token: 0x060019C2 RID: 6594 RVA: 0x000544F8 File Offset: 0x000526F8
		[NullableContext(1)]
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T Add<[Nullable(2)] T>(ref T source, [NativeInteger] IntPtr elementOffset)
		{
			return UnsafeRaw.AddByteOffset<T>(ref source, elementOffset * Unsafe.PerTypeValues<T>.TypeSize);
		}

		// Token: 0x060019C3 RID: 6595 RVA: 0x00054507 File Offset: 0x00052707
		[NullableContext(1)]
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T Add<[Nullable(2)] T>(ref T source, [NativeInteger] UIntPtr elementOffset)
		{
			return UnsafeRaw.AddByteOffset<T>(ref source, elementOffset * (UIntPtr)Unsafe.PerTypeValues<T>.TypeSize);
		}

		// Token: 0x060019C4 RID: 6596 RVA: 0x00054516 File Offset: 0x00052716
		[NullableContext(1)]
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T Subtract<[Nullable(2)] T>(ref T source, int elementOffset)
		{
			return UnsafeRaw.SubtractByteOffset<T>(ref source, (IntPtr)elementOffset * Unsafe.PerTypeValues<T>.TypeSize);
		}

		// Token: 0x060019C5 RID: 6597 RVA: 0x00054526 File Offset: 0x00052726
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void* Subtract<[Nullable(2)] T>(void* source, int elementOffset)
		{
			return (void*)((byte*)source - (long)((IntPtr)elementOffset * Unsafe.PerTypeValues<T>.TypeSize));
		}

		// Token: 0x060019C6 RID: 6598 RVA: 0x00054534 File Offset: 0x00052734
		[NullableContext(1)]
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T Subtract<[Nullable(2)] T>(ref T source, [NativeInteger] IntPtr elementOffset)
		{
			return UnsafeRaw.SubtractByteOffset<T>(ref source, elementOffset * Unsafe.PerTypeValues<T>.TypeSize);
		}

		// Token: 0x060019C7 RID: 6599 RVA: 0x00054543 File Offset: 0x00052743
		[NullableContext(1)]
		[NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T Subtract<[Nullable(2)] T>(ref T source, [NativeInteger] UIntPtr elementOffset)
		{
			return UnsafeRaw.SubtractByteOffset<T>(ref source, elementOffset * (UIntPtr)Unsafe.PerTypeValues<T>.TypeSize);
		}

		// Token: 0x0200048F RID: 1167
		private static class PerTypeValues<[Nullable(2)] T>
		{
			// Token: 0x060019C8 RID: 6600 RVA: 0x00054554 File Offset: 0x00052754
			[return: NativeInteger]
			private static IntPtr ComputeTypeSize()
			{
				T[] array = new T[2];
				return UnsafeRaw.ByteOffset<T>(ref array[0], ref array[1]);
			}

			// Token: 0x04001087 RID: 4231
			[NativeInteger]
			public static readonly IntPtr TypeSize = Unsafe.PerTypeValues<T>.ComputeTypeSize();
		}
	}
}
