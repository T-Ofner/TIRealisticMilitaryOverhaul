using System;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;

namespace MonoMod.Backports.ILHelpers
{
	// Token: 0x020007DB RID: 2011
	internal static class UnsafeRaw
	{
		// Token: 0x0600259B RID: 9627 RVA: 0x00082F2F File Offset: 0x0008112F
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static T Read<T>(void* source)
		{
			return *(T*)source;
		}

		// Token: 0x0600259C RID: 9628 RVA: 0x00082F37 File Offset: 0x00081137
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static T ReadUnaligned<T>(void* source)
		{
			return *(T*)source;
		}

		// Token: 0x0600259D RID: 9629 RVA: 0x00082F37 File Offset: 0x00081137
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static T ReadUnaligned<T>(ref byte source)
		{
			return source;
		}

		// Token: 0x0600259E RID: 9630 RVA: 0x00082F42 File Offset: 0x00081142
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void Write<T>(void* destination, T value)
		{
			*(T*)destination = value;
		}

		// Token: 0x0600259F RID: 9631 RVA: 0x00082F4B File Offset: 0x0008114B
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteUnaligned<T>(void* destination, T value)
		{
			*(T*)destination = value;
		}

		// Token: 0x060025A0 RID: 9632 RVA: 0x00082F4B File Offset: 0x0008114B
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void WriteUnaligned<T>(ref byte destination, T value)
		{
			destination = value;
		}

		// Token: 0x060025A1 RID: 9633 RVA: 0x00082F57 File Offset: 0x00081157
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void Copy<T>(void* destination, ref T source)
		{
			*(T*)destination = source;
		}

		// Token: 0x060025A2 RID: 9634 RVA: 0x00082F57 File Offset: 0x00081157
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void Copy<T>(ref T destination, void* source)
		{
			destination = *(T*)source;
		}

		// Token: 0x060025A3 RID: 9635 RVA: 0x00082F65 File Offset: 0x00081165
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void* AsPointer<T>(ref T value)
		{
			return (void*)(&value);
		}

		// Token: 0x060025A4 RID: 9636 RVA: 0x000193CD File Offset: 0x000175CD
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SkipInit<T>(out T value)
		{
		}

		// Token: 0x060025A5 RID: 9637 RVA: 0x00082F69 File Offset: 0x00081169
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int SizeOf<T>()
		{
			return sizeof(T);
		}

		// Token: 0x060025A6 RID: 9638 RVA: 0x00082F71 File Offset: 0x00081171
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void CopyBlock(void* destination, void* source, uint byteCount)
		{
			cpblk(destination, source, byteCount);
		}

		// Token: 0x060025A7 RID: 9639 RVA: 0x00082F71 File Offset: 0x00081171
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CopyBlock(ref byte destination, ref byte source, uint byteCount)
		{
			cpblk(ref destination, ref source, byteCount);
		}

		// Token: 0x060025A8 RID: 9640 RVA: 0x00082F78 File Offset: 0x00081178
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void CopyBlockUnaligned(void* destination, void* source, uint byteCount)
		{
			cpblk(destination, source, byteCount);
		}

		// Token: 0x060025A9 RID: 9641 RVA: 0x00082F78 File Offset: 0x00081178
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CopyBlockUnaligned(ref byte destination, ref byte source, uint byteCount)
		{
			cpblk(ref destination, ref source, byteCount);
		}

		// Token: 0x060025AA RID: 9642 RVA: 0x00082F82 File Offset: 0x00081182
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void InitBlock(void* startAddress, byte value, uint byteCount)
		{
			initblk(startAddress, value, byteCount);
		}

		// Token: 0x060025AB RID: 9643 RVA: 0x00082F82 File Offset: 0x00081182
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void InitBlock(ref byte startAddress, byte value, uint byteCount)
		{
			initblk(ref startAddress, value, byteCount);
		}

		// Token: 0x060025AC RID: 9644 RVA: 0x00082F89 File Offset: 0x00081189
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void InitBlockUnaligned(void* startAddress, byte value, uint byteCount)
		{
			initblk(startAddress, value, byteCount);
		}

		// Token: 0x060025AD RID: 9645 RVA: 0x00082F89 File Offset: 0x00081189
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void InitBlockUnaligned(ref byte startAddress, byte value, uint byteCount)
		{
			initblk(ref startAddress, value, byteCount);
		}

		// Token: 0x060025AE RID: 9646 RVA: 0x000190F4 File Offset: 0x000172F4
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static T As<T>(object o) where T : class
		{
			return o;
		}

		// Token: 0x060025AF RID: 9647 RVA: 0x00082F94 File Offset: 0x00081194
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static ref T AsRef<T>(void* source)
		{
			return ref *(T*)source;
		}

		// Token: 0x060025B0 RID: 9648 RVA: 0x000190F4 File Offset: 0x000172F4
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T AsRef<T>(in T source)
		{
			return ref source;
		}

		// Token: 0x060025B1 RID: 9649 RVA: 0x000190F4 File Offset: 0x000172F4
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref TTo As<TFrom, TTo>(ref TFrom source)
		{
			return ref source;
		}

		// Token: 0x060025B2 RID: 9650 RVA: 0x00082FA4 File Offset: 0x000811A4
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T Unbox<T>(object box) where T : struct
		{
			return ref (T)box;
		}

		// Token: 0x060025B3 RID: 9651 RVA: 0x00082FAC File Offset: 0x000811AC
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T Add<T>(ref T source, int elementOffset)
		{
			return (ref source) + (IntPtr)elementOffset * (IntPtr)sizeof(T);
		}

		// Token: 0x060025B4 RID: 9652 RVA: 0x00082FAC File Offset: 0x000811AC
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void* Add<T>(void* source, int elementOffset)
		{
			return (void*)((byte*)source + (IntPtr)elementOffset * (IntPtr)sizeof(T));
		}

		// Token: 0x060025B5 RID: 9653 RVA: 0x00082FB9 File Offset: 0x000811B9
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T Add<T>(ref T source, [NativeInteger] IntPtr elementOffset)
		{
			return (ref source) + elementOffset * (IntPtr)sizeof(T);
		}

		// Token: 0x060025B6 RID: 9654 RVA: 0x00082FB9 File Offset: 0x000811B9
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T Add<T>(ref T source, [NativeInteger] UIntPtr elementOffset)
		{
			return (ref source) + elementOffset * (UIntPtr)sizeof(T);
		}

		// Token: 0x060025B7 RID: 9655 RVA: 0x00082FC5 File Offset: 0x000811C5
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T AddByteOffset<T>(ref T source, [NativeInteger] IntPtr byteOffset)
		{
			return (ref source) + byteOffset;
		}

		// Token: 0x060025B8 RID: 9656 RVA: 0x00082FC5 File Offset: 0x000811C5
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T AddByteOffset<T>(ref T source, [NativeInteger] UIntPtr byteOffset)
		{
			return (ref source) + byteOffset;
		}

		// Token: 0x060025B9 RID: 9657 RVA: 0x00082FCA File Offset: 0x000811CA
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T Subtract<T>(ref T source, int elementOffset)
		{
			return (ref source) - (IntPtr)elementOffset * (IntPtr)sizeof(T);
		}

		// Token: 0x060025BA RID: 9658 RVA: 0x00082FCA File Offset: 0x000811CA
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void* Subtract<T>(void* source, int elementOffset)
		{
			return (void*)((byte*)source - (IntPtr)elementOffset * (IntPtr)sizeof(T));
		}

		// Token: 0x060025BB RID: 9659 RVA: 0x00082FD7 File Offset: 0x000811D7
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T Subtract<T>(ref T source, [NativeInteger] IntPtr elementOffset)
		{
			return (ref source) - elementOffset * (IntPtr)sizeof(T);
		}

		// Token: 0x060025BC RID: 9660 RVA: 0x00082FD7 File Offset: 0x000811D7
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T Subtract<T>(ref T source, [NativeInteger] UIntPtr elementOffset)
		{
			return (ref source) - elementOffset * (UIntPtr)sizeof(T);
		}

		// Token: 0x060025BD RID: 9661 RVA: 0x00082FE3 File Offset: 0x000811E3
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T SubtractByteOffset<T>(ref T source, [NativeInteger] IntPtr byteOffset)
		{
			return (ref source) - byteOffset;
		}

		// Token: 0x060025BE RID: 9662 RVA: 0x00082FE3 File Offset: 0x000811E3
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T SubtractByteOffset<T>(ref T source, [NativeInteger] UIntPtr byteOffset)
		{
			return (ref source) - byteOffset;
		}

		// Token: 0x060025BF RID: 9663 RVA: 0x00082FE8 File Offset: 0x000811E8
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: NativeInteger]
		public static IntPtr ByteOffset<T>(ref T origin, ref T target)
		{
			return (ref target) - (ref origin);
		}

		// Token: 0x060025C0 RID: 9664 RVA: 0x00082FED File Offset: 0x000811ED
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool AreSame<T>(ref T left, ref T right)
		{
			return (ref left) == (ref right);
		}

		// Token: 0x060025C1 RID: 9665 RVA: 0x00082FF3 File Offset: 0x000811F3
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsAddressGreaterThan<T>(ref T left, ref T right)
		{
			return (ref left) != (ref right);
		}

		// Token: 0x060025C2 RID: 9666 RVA: 0x00082FF9 File Offset: 0x000811F9
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsAddressLessThan<T>(ref T left, ref T right)
		{
			return (ref left) < (ref right);
		}

		// Token: 0x060025C3 RID: 9667 RVA: 0x00082FFF File Offset: 0x000811FF
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsNullRef<T>(ref T source)
		{
			return (ref source) == (UIntPtr)0;
		}

		// Token: 0x060025C4 RID: 9668 RVA: 0x00083006 File Offset: 0x00081206
		[global::System.Runtime.Versioning.NonVersionable]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T NullRef<T>()
		{
			return (UIntPtr)0;
		}
	}
}
