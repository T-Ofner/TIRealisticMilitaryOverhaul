using System;
using System.Runtime.CompilerServices;

namespace System.Buffers.Binary
{
	// Token: 0x020009A9 RID: 2473
	public static class BinaryPrimitives
	{
		// Token: 0x06005A6A RID: 23146 RVA: 0x00002119 File Offset: 0x00000319
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static sbyte ReverseEndianness(sbyte value)
		{
			return value;
		}

		// Token: 0x06005A6B RID: 23147 RVA: 0x0012C496 File Offset: 0x0012A696
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static short ReverseEndianness(short value)
		{
			return (short)(((int)(value & 255) << 8) | (((int)value & 65280) >> 8));
		}

		// Token: 0x06005A6C RID: 23148 RVA: 0x0012C4AC File Offset: 0x0012A6AC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int ReverseEndianness(int value)
		{
			return (int)BinaryPrimitives.ReverseEndianness((uint)value);
		}

		// Token: 0x06005A6D RID: 23149 RVA: 0x0012C4B4 File Offset: 0x0012A6B4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long ReverseEndianness(long value)
		{
			return (long)BinaryPrimitives.ReverseEndianness((ulong)value);
		}

		// Token: 0x06005A6E RID: 23150 RVA: 0x00002119 File Offset: 0x00000319
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static byte ReverseEndianness(byte value)
		{
			return value;
		}

		// Token: 0x06005A6F RID: 23151 RVA: 0x0012C4BC File Offset: 0x0012A6BC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ushort ReverseEndianness(ushort value)
		{
			return (ushort)(((int)(value & 255) << 8) | (int)((uint)(value & 65280) >> 8));
		}

		// Token: 0x06005A70 RID: 23152 RVA: 0x0012C4D2 File Offset: 0x0012A6D2
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint ReverseEndianness(uint value)
		{
			value = (value << 16) | (value >> 16);
			value = ((value & 16711935U) << 8) | ((value & 4278255360U) >> 8);
			return value;
		}

		// Token: 0x06005A71 RID: 23153 RVA: 0x0012C4F8 File Offset: 0x0012A6F8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong ReverseEndianness(ulong value)
		{
			value = (value << 32) | (value >> 32);
			value = ((value & 281470681808895UL) << 16) | ((value & 18446462603027742720UL) >> 16);
			value = ((value & 71777214294589695UL) << 8) | ((value & 18374966859414961920UL) >> 8);
			return value;
		}

		// Token: 0x06005A72 RID: 23154 RVA: 0x0012C550 File Offset: 0x0012A750
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static T ReadMachineEndian<T>(ReadOnlySpan<byte> buffer) where T : struct
		{
			if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
			{
				throw new ArgumentException(SR.Format("Cannot use type '{0}'. Only value types without pointers or references are supported.", typeof(T)));
			}
			if (Unsafe.SizeOf<T>() > buffer.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			return Unsafe.ReadUnaligned<T>(buffer.DangerousGetPinnableReference());
		}

		// Token: 0x06005A73 RID: 23155 RVA: 0x0012C5A0 File Offset: 0x0012A7A0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryReadMachineEndian<T>(ReadOnlySpan<byte> buffer, out T value) where T : struct
		{
			if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
			{
				throw new ArgumentException(SR.Format("Cannot use type '{0}'. Only value types without pointers or references are supported.", typeof(T)));
			}
			if ((long)Unsafe.SizeOf<T>() > (long)((ulong)buffer.Length))
			{
				value = default(T);
				return false;
			}
			value = Unsafe.ReadUnaligned<T>(buffer.DangerousGetPinnableReference());
			return true;
		}

		// Token: 0x06005A74 RID: 23156 RVA: 0x0012C5FC File Offset: 0x0012A7FC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static short ReadInt16BigEndian(ReadOnlySpan<byte> buffer)
		{
			short num = BinaryPrimitives.ReadMachineEndian<short>(buffer);
			if (BitConverter.IsLittleEndian)
			{
				num = BinaryPrimitives.ReverseEndianness(num);
			}
			return num;
		}

		// Token: 0x06005A75 RID: 23157 RVA: 0x0012C620 File Offset: 0x0012A820
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int ReadInt32BigEndian(ReadOnlySpan<byte> buffer)
		{
			int num = BinaryPrimitives.ReadMachineEndian<int>(buffer);
			if (BitConverter.IsLittleEndian)
			{
				num = BinaryPrimitives.ReverseEndianness(num);
			}
			return num;
		}

		// Token: 0x06005A76 RID: 23158 RVA: 0x0012C644 File Offset: 0x0012A844
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long ReadInt64BigEndian(ReadOnlySpan<byte> buffer)
		{
			long num = BinaryPrimitives.ReadMachineEndian<long>(buffer);
			if (BitConverter.IsLittleEndian)
			{
				num = BinaryPrimitives.ReverseEndianness(num);
			}
			return num;
		}

		// Token: 0x06005A77 RID: 23159 RVA: 0x0012C668 File Offset: 0x0012A868
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ushort ReadUInt16BigEndian(ReadOnlySpan<byte> buffer)
		{
			ushort num = BinaryPrimitives.ReadMachineEndian<ushort>(buffer);
			if (BitConverter.IsLittleEndian)
			{
				num = BinaryPrimitives.ReverseEndianness(num);
			}
			return num;
		}

		// Token: 0x06005A78 RID: 23160 RVA: 0x0012C68C File Offset: 0x0012A88C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint ReadUInt32BigEndian(ReadOnlySpan<byte> buffer)
		{
			uint num = BinaryPrimitives.ReadMachineEndian<uint>(buffer);
			if (BitConverter.IsLittleEndian)
			{
				num = BinaryPrimitives.ReverseEndianness(num);
			}
			return num;
		}

		// Token: 0x06005A79 RID: 23161 RVA: 0x0012C6B0 File Offset: 0x0012A8B0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong ReadUInt64BigEndian(ReadOnlySpan<byte> buffer)
		{
			ulong num = BinaryPrimitives.ReadMachineEndian<ulong>(buffer);
			if (BitConverter.IsLittleEndian)
			{
				num = BinaryPrimitives.ReverseEndianness(num);
			}
			return num;
		}

		// Token: 0x06005A7A RID: 23162 RVA: 0x0012C6D3 File Offset: 0x0012A8D3
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryReadInt16BigEndian(ReadOnlySpan<byte> buffer, out short value)
		{
			bool flag = BinaryPrimitives.TryReadMachineEndian<short>(buffer, out value);
			if (BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return flag;
		}

		// Token: 0x06005A7B RID: 23163 RVA: 0x0012C6EC File Offset: 0x0012A8EC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryReadInt32BigEndian(ReadOnlySpan<byte> buffer, out int value)
		{
			bool flag = BinaryPrimitives.TryReadMachineEndian<int>(buffer, out value);
			if (BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return flag;
		}

		// Token: 0x06005A7C RID: 23164 RVA: 0x0012C705 File Offset: 0x0012A905
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryReadInt64BigEndian(ReadOnlySpan<byte> buffer, out long value)
		{
			bool flag = BinaryPrimitives.TryReadMachineEndian<long>(buffer, out value);
			if (BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return flag;
		}

		// Token: 0x06005A7D RID: 23165 RVA: 0x0012C71E File Offset: 0x0012A91E
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryReadUInt16BigEndian(ReadOnlySpan<byte> buffer, out ushort value)
		{
			bool flag = BinaryPrimitives.TryReadMachineEndian<ushort>(buffer, out value);
			if (BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return flag;
		}

		// Token: 0x06005A7E RID: 23166 RVA: 0x0012C737 File Offset: 0x0012A937
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryReadUInt32BigEndian(ReadOnlySpan<byte> buffer, out uint value)
		{
			bool flag = BinaryPrimitives.TryReadMachineEndian<uint>(buffer, out value);
			if (BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return flag;
		}

		// Token: 0x06005A7F RID: 23167 RVA: 0x0012C750 File Offset: 0x0012A950
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryReadUInt64BigEndian(ReadOnlySpan<byte> buffer, out ulong value)
		{
			bool flag = BinaryPrimitives.TryReadMachineEndian<ulong>(buffer, out value);
			if (BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return flag;
		}

		// Token: 0x06005A80 RID: 23168 RVA: 0x0012C76C File Offset: 0x0012A96C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static short ReadInt16LittleEndian(ReadOnlySpan<byte> buffer)
		{
			short num = BinaryPrimitives.ReadMachineEndian<short>(buffer);
			if (!BitConverter.IsLittleEndian)
			{
				num = BinaryPrimitives.ReverseEndianness(num);
			}
			return num;
		}

		// Token: 0x06005A81 RID: 23169 RVA: 0x0012C790 File Offset: 0x0012A990
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int ReadInt32LittleEndian(ReadOnlySpan<byte> buffer)
		{
			int num = BinaryPrimitives.ReadMachineEndian<int>(buffer);
			if (!BitConverter.IsLittleEndian)
			{
				num = BinaryPrimitives.ReverseEndianness(num);
			}
			return num;
		}

		// Token: 0x06005A82 RID: 23170 RVA: 0x0012C7B4 File Offset: 0x0012A9B4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long ReadInt64LittleEndian(ReadOnlySpan<byte> buffer)
		{
			long num = BinaryPrimitives.ReadMachineEndian<long>(buffer);
			if (!BitConverter.IsLittleEndian)
			{
				num = BinaryPrimitives.ReverseEndianness(num);
			}
			return num;
		}

		// Token: 0x06005A83 RID: 23171 RVA: 0x0012C7D8 File Offset: 0x0012A9D8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ushort ReadUInt16LittleEndian(ReadOnlySpan<byte> buffer)
		{
			ushort num = BinaryPrimitives.ReadMachineEndian<ushort>(buffer);
			if (!BitConverter.IsLittleEndian)
			{
				num = BinaryPrimitives.ReverseEndianness(num);
			}
			return num;
		}

		// Token: 0x06005A84 RID: 23172 RVA: 0x0012C7FC File Offset: 0x0012A9FC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint ReadUInt32LittleEndian(ReadOnlySpan<byte> buffer)
		{
			uint num = BinaryPrimitives.ReadMachineEndian<uint>(buffer);
			if (!BitConverter.IsLittleEndian)
			{
				num = BinaryPrimitives.ReverseEndianness(num);
			}
			return num;
		}

		// Token: 0x06005A85 RID: 23173 RVA: 0x0012C820 File Offset: 0x0012AA20
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong ReadUInt64LittleEndian(ReadOnlySpan<byte> buffer)
		{
			ulong num = BinaryPrimitives.ReadMachineEndian<ulong>(buffer);
			if (!BitConverter.IsLittleEndian)
			{
				num = BinaryPrimitives.ReverseEndianness(num);
			}
			return num;
		}

		// Token: 0x06005A86 RID: 23174 RVA: 0x0012C843 File Offset: 0x0012AA43
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryReadInt16LittleEndian(ReadOnlySpan<byte> buffer, out short value)
		{
			bool flag = BinaryPrimitives.TryReadMachineEndian<short>(buffer, out value);
			if (!BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return flag;
		}

		// Token: 0x06005A87 RID: 23175 RVA: 0x0012C85C File Offset: 0x0012AA5C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryReadInt32LittleEndian(ReadOnlySpan<byte> buffer, out int value)
		{
			bool flag = BinaryPrimitives.TryReadMachineEndian<int>(buffer, out value);
			if (!BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return flag;
		}

		// Token: 0x06005A88 RID: 23176 RVA: 0x0012C875 File Offset: 0x0012AA75
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryReadInt64LittleEndian(ReadOnlySpan<byte> buffer, out long value)
		{
			bool flag = BinaryPrimitives.TryReadMachineEndian<long>(buffer, out value);
			if (!BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return flag;
		}

		// Token: 0x06005A89 RID: 23177 RVA: 0x0012C88E File Offset: 0x0012AA8E
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryReadUInt16LittleEndian(ReadOnlySpan<byte> buffer, out ushort value)
		{
			bool flag = BinaryPrimitives.TryReadMachineEndian<ushort>(buffer, out value);
			if (!BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return flag;
		}

		// Token: 0x06005A8A RID: 23178 RVA: 0x0012C8A7 File Offset: 0x0012AAA7
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryReadUInt32LittleEndian(ReadOnlySpan<byte> buffer, out uint value)
		{
			bool flag = BinaryPrimitives.TryReadMachineEndian<uint>(buffer, out value);
			if (!BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return flag;
		}

		// Token: 0x06005A8B RID: 23179 RVA: 0x0012C8C0 File Offset: 0x0012AAC0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryReadUInt64LittleEndian(ReadOnlySpan<byte> buffer, out ulong value)
		{
			bool flag = BinaryPrimitives.TryReadMachineEndian<ulong>(buffer, out value);
			if (!BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return flag;
		}

		// Token: 0x06005A8C RID: 23180 RVA: 0x0012C8DC File Offset: 0x0012AADC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void WriteMachineEndian<T>(Span<byte> buffer, ref T value) where T : struct
		{
			if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
			{
				throw new ArgumentException(SR.Format("Cannot use type '{0}'. Only value types without pointers or references are supported.", typeof(T)));
			}
			if (Unsafe.SizeOf<T>() > buffer.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			Unsafe.WriteUnaligned<T>(buffer.DangerousGetPinnableReference(), value);
		}

		// Token: 0x06005A8D RID: 23181 RVA: 0x0012C930 File Offset: 0x0012AB30
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryWriteMachineEndian<T>(Span<byte> buffer, ref T value) where T : struct
		{
			if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
			{
				throw new ArgumentException(SR.Format("Cannot use type '{0}'. Only value types without pointers or references are supported.", typeof(T)));
			}
			if ((long)Unsafe.SizeOf<T>() > (long)((ulong)buffer.Length))
			{
				return false;
			}
			Unsafe.WriteUnaligned<T>(buffer.DangerousGetPinnableReference(), value);
			return true;
		}

		// Token: 0x06005A8E RID: 23182 RVA: 0x0012C983 File Offset: 0x0012AB83
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void WriteInt16BigEndian(Span<byte> buffer, short value)
		{
			if (BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			BinaryPrimitives.WriteMachineEndian<short>(buffer, ref value);
		}

		// Token: 0x06005A8F RID: 23183 RVA: 0x0012C99C File Offset: 0x0012AB9C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void WriteInt32BigEndian(Span<byte> buffer, int value)
		{
			if (BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			BinaryPrimitives.WriteMachineEndian<int>(buffer, ref value);
		}

		// Token: 0x06005A90 RID: 23184 RVA: 0x0012C9B5 File Offset: 0x0012ABB5
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void WriteInt64BigEndian(Span<byte> buffer, long value)
		{
			if (BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			BinaryPrimitives.WriteMachineEndian<long>(buffer, ref value);
		}

		// Token: 0x06005A91 RID: 23185 RVA: 0x0012C9CE File Offset: 0x0012ABCE
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void WriteUInt16BigEndian(Span<byte> buffer, ushort value)
		{
			if (BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			BinaryPrimitives.WriteMachineEndian<ushort>(buffer, ref value);
		}

		// Token: 0x06005A92 RID: 23186 RVA: 0x0012C9E7 File Offset: 0x0012ABE7
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void WriteUInt32BigEndian(Span<byte> buffer, uint value)
		{
			if (BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			BinaryPrimitives.WriteMachineEndian<uint>(buffer, ref value);
		}

		// Token: 0x06005A93 RID: 23187 RVA: 0x0012CA00 File Offset: 0x0012AC00
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void WriteUInt64BigEndian(Span<byte> buffer, ulong value)
		{
			if (BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			BinaryPrimitives.WriteMachineEndian<ulong>(buffer, ref value);
		}

		// Token: 0x06005A94 RID: 23188 RVA: 0x0012CA19 File Offset: 0x0012AC19
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryWriteInt16BigEndian(Span<byte> buffer, short value)
		{
			if (BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return BinaryPrimitives.TryWriteMachineEndian<short>(buffer, ref value);
		}

		// Token: 0x06005A95 RID: 23189 RVA: 0x0012CA32 File Offset: 0x0012AC32
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryWriteInt32BigEndian(Span<byte> buffer, int value)
		{
			if (BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return BinaryPrimitives.TryWriteMachineEndian<int>(buffer, ref value);
		}

		// Token: 0x06005A96 RID: 23190 RVA: 0x0012CA4B File Offset: 0x0012AC4B
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryWriteInt64BigEndian(Span<byte> buffer, long value)
		{
			if (BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return BinaryPrimitives.TryWriteMachineEndian<long>(buffer, ref value);
		}

		// Token: 0x06005A97 RID: 23191 RVA: 0x0012CA64 File Offset: 0x0012AC64
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryWriteUInt16BigEndian(Span<byte> buffer, ushort value)
		{
			if (BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return BinaryPrimitives.TryWriteMachineEndian<ushort>(buffer, ref value);
		}

		// Token: 0x06005A98 RID: 23192 RVA: 0x0012CA7D File Offset: 0x0012AC7D
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryWriteUInt32BigEndian(Span<byte> buffer, uint value)
		{
			if (BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return BinaryPrimitives.TryWriteMachineEndian<uint>(buffer, ref value);
		}

		// Token: 0x06005A99 RID: 23193 RVA: 0x0012CA96 File Offset: 0x0012AC96
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryWriteUInt64BigEndian(Span<byte> buffer, ulong value)
		{
			if (BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return BinaryPrimitives.TryWriteMachineEndian<ulong>(buffer, ref value);
		}

		// Token: 0x06005A9A RID: 23194 RVA: 0x0012CAAF File Offset: 0x0012ACAF
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void WriteInt16LittleEndian(Span<byte> buffer, short value)
		{
			if (!BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			BinaryPrimitives.WriteMachineEndian<short>(buffer, ref value);
		}

		// Token: 0x06005A9B RID: 23195 RVA: 0x0012CAC8 File Offset: 0x0012ACC8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void WriteInt32LittleEndian(Span<byte> buffer, int value)
		{
			if (!BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			BinaryPrimitives.WriteMachineEndian<int>(buffer, ref value);
		}

		// Token: 0x06005A9C RID: 23196 RVA: 0x0012CAE1 File Offset: 0x0012ACE1
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void WriteInt64LittleEndian(Span<byte> buffer, long value)
		{
			if (!BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			BinaryPrimitives.WriteMachineEndian<long>(buffer, ref value);
		}

		// Token: 0x06005A9D RID: 23197 RVA: 0x0012CAFA File Offset: 0x0012ACFA
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void WriteUInt16LittleEndian(Span<byte> buffer, ushort value)
		{
			if (!BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			BinaryPrimitives.WriteMachineEndian<ushort>(buffer, ref value);
		}

		// Token: 0x06005A9E RID: 23198 RVA: 0x0012CB13 File Offset: 0x0012AD13
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void WriteUInt32LittleEndian(Span<byte> buffer, uint value)
		{
			if (!BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			BinaryPrimitives.WriteMachineEndian<uint>(buffer, ref value);
		}

		// Token: 0x06005A9F RID: 23199 RVA: 0x0012CB2C File Offset: 0x0012AD2C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void WriteUInt64LittleEndian(Span<byte> buffer, ulong value)
		{
			if (!BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			BinaryPrimitives.WriteMachineEndian<ulong>(buffer, ref value);
		}

		// Token: 0x06005AA0 RID: 23200 RVA: 0x0012CB45 File Offset: 0x0012AD45
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryWriteInt16LittleEndian(Span<byte> buffer, short value)
		{
			if (!BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return BinaryPrimitives.TryWriteMachineEndian<short>(buffer, ref value);
		}

		// Token: 0x06005AA1 RID: 23201 RVA: 0x0012CB5E File Offset: 0x0012AD5E
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryWriteInt32LittleEndian(Span<byte> buffer, int value)
		{
			if (!BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return BinaryPrimitives.TryWriteMachineEndian<int>(buffer, ref value);
		}

		// Token: 0x06005AA2 RID: 23202 RVA: 0x0012CB77 File Offset: 0x0012AD77
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryWriteInt64LittleEndian(Span<byte> buffer, long value)
		{
			if (!BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return BinaryPrimitives.TryWriteMachineEndian<long>(buffer, ref value);
		}

		// Token: 0x06005AA3 RID: 23203 RVA: 0x0012CB90 File Offset: 0x0012AD90
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryWriteUInt16LittleEndian(Span<byte> buffer, ushort value)
		{
			if (!BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return BinaryPrimitives.TryWriteMachineEndian<ushort>(buffer, ref value);
		}

		// Token: 0x06005AA4 RID: 23204 RVA: 0x0012CBA9 File Offset: 0x0012ADA9
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryWriteUInt32LittleEndian(Span<byte> buffer, uint value)
		{
			if (!BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return BinaryPrimitives.TryWriteMachineEndian<uint>(buffer, ref value);
		}

		// Token: 0x06005AA5 RID: 23205 RVA: 0x0012CBC2 File Offset: 0x0012ADC2
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryWriteUInt64LittleEndian(Span<byte> buffer, ulong value)
		{
			if (!BitConverter.IsLittleEndian)
			{
				value = BinaryPrimitives.ReverseEndianness(value);
			}
			return BinaryPrimitives.TryWriteMachineEndian<ulong>(buffer, ref value);
		}
	}
}
