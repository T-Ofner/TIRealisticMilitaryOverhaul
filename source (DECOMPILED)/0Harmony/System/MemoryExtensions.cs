using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x02000452 RID: 1106
	internal static class MemoryExtensions
	{
		// Token: 0x0600177D RID: 6013 RVA: 0x0004B518 File Offset: 0x00049718
		public static global::System.ReadOnlySpan<char> Trim(this global::System.ReadOnlySpan<char> span)
		{
			return span.TrimStart().TrimEnd();
		}

		// Token: 0x0600177E RID: 6014 RVA: 0x0004B528 File Offset: 0x00049728
		public unsafe static global::System.ReadOnlySpan<char> TrimStart(this global::System.ReadOnlySpan<char> span)
		{
			int num = 0;
			while (num < span.Length && char.IsWhiteSpace((char)(*span[num])))
			{
				num++;
			}
			return span.Slice(num);
		}

		// Token: 0x0600177F RID: 6015 RVA: 0x0004B560 File Offset: 0x00049760
		public unsafe static global::System.ReadOnlySpan<char> TrimEnd(this global::System.ReadOnlySpan<char> span)
		{
			int num = span.Length - 1;
			while (num >= 0 && char.IsWhiteSpace((char)(*span[num])))
			{
				num--;
			}
			return span.Slice(0, num + 1);
		}

		// Token: 0x06001780 RID: 6016 RVA: 0x0004B59C File Offset: 0x0004979C
		public static global::System.ReadOnlySpan<char> Trim(this global::System.ReadOnlySpan<char> span, char trimChar)
		{
			return span.TrimStart(trimChar).TrimEnd(trimChar);
		}

		// Token: 0x06001781 RID: 6017 RVA: 0x0004B5AC File Offset: 0x000497AC
		public unsafe static global::System.ReadOnlySpan<char> TrimStart(this global::System.ReadOnlySpan<char> span, char trimChar)
		{
			int num = 0;
			while (num < span.Length && *span[num] == (ushort)trimChar)
			{
				num++;
			}
			return span.Slice(num);
		}

		// Token: 0x06001782 RID: 6018 RVA: 0x0004B5E0 File Offset: 0x000497E0
		public unsafe static global::System.ReadOnlySpan<char> TrimEnd(this global::System.ReadOnlySpan<char> span, char trimChar)
		{
			int num = span.Length - 1;
			while (num >= 0 && *span[num] == (ushort)trimChar)
			{
				num--;
			}
			return span.Slice(0, num + 1);
		}

		// Token: 0x06001783 RID: 6019 RVA: 0x0004B618 File Offset: 0x00049818
		public static global::System.ReadOnlySpan<char> Trim(this global::System.ReadOnlySpan<char> span, global::System.ReadOnlySpan<char> trimChars)
		{
			return span.TrimStart(trimChars).TrimEnd(trimChars);
		}

		// Token: 0x06001784 RID: 6020 RVA: 0x0004B628 File Offset: 0x00049828
		public unsafe static global::System.ReadOnlySpan<char> TrimStart(this global::System.ReadOnlySpan<char> span, global::System.ReadOnlySpan<char> trimChars)
		{
			if (trimChars.IsEmpty)
			{
				return span.TrimStart();
			}
			int i = 0;
			IL_0040:
			while (i < span.Length)
			{
				for (int j = 0; j < trimChars.Length; j++)
				{
					if (*span[i] == *trimChars[j])
					{
						i++;
						goto IL_0040;
					}
				}
				break;
			}
			return span.Slice(i);
		}

		// Token: 0x06001785 RID: 6021 RVA: 0x0004B688 File Offset: 0x00049888
		public unsafe static global::System.ReadOnlySpan<char> TrimEnd(this global::System.ReadOnlySpan<char> span, global::System.ReadOnlySpan<char> trimChars)
		{
			if (trimChars.IsEmpty)
			{
				return span.TrimEnd();
			}
			int i = span.Length - 1;
			IL_0048:
			while (i >= 0)
			{
				for (int j = 0; j < trimChars.Length; j++)
				{
					if (*span[i] == *trimChars[j])
					{
						i--;
						goto IL_0048;
					}
				}
				break;
			}
			return span.Slice(0, i + 1);
		}

		// Token: 0x06001786 RID: 6022 RVA: 0x0004B6EC File Offset: 0x000498EC
		public unsafe static bool IsWhiteSpace(this global::System.ReadOnlySpan<char> span)
		{
			for (int i = 0; i < span.Length; i++)
			{
				if (!char.IsWhiteSpace((char)(*span[i])))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001787 RID: 6023 RVA: 0x0004B720 File Offset: 0x00049920
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static int IndexOf<[Nullable(0)] T>([Nullable(new byte[] { 0, 1 })] this global::System.Span<T> span, T value) where T : IEquatable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.IndexOf(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), *Unsafe.As<T, byte>(ref value), span.Length);
			}
			if (typeof(T) == typeof(char))
			{
				return SpanHelpers.IndexOf(Unsafe.As<T, char>(MemoryMarshal.GetReference<T>(span)), *Unsafe.As<T, char>(ref value), span.Length);
			}
			return SpanHelpers.IndexOf<T>(MemoryMarshal.GetReference<T>(span), value, span.Length);
		}

		// Token: 0x06001788 RID: 6024 RVA: 0x0004B7B8 File Offset: 0x000499B8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int IndexOf<T>([Nullable(new byte[] { 0, 1 })] this global::System.Span<T> span, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> value) where T : IEquatable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.IndexOf(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), span.Length, Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(value)), value.Length);
			}
			return SpanHelpers.IndexOf<T>(MemoryMarshal.GetReference<T>(span), span.Length, MemoryMarshal.GetReference<T>(value), value.Length);
		}

		// Token: 0x06001789 RID: 6025 RVA: 0x0004B82C File Offset: 0x00049A2C
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static int LastIndexOf<[Nullable(0)] T>([Nullable(new byte[] { 0, 1 })] this global::System.Span<T> span, T value) where T : IEquatable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.LastIndexOf(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), *Unsafe.As<T, byte>(ref value), span.Length);
			}
			if (typeof(T) == typeof(char))
			{
				return SpanHelpers.LastIndexOf(Unsafe.As<T, char>(MemoryMarshal.GetReference<T>(span)), *Unsafe.As<T, char>(ref value), span.Length);
			}
			return SpanHelpers.LastIndexOf<T>(MemoryMarshal.GetReference<T>(span), value, span.Length);
		}

		// Token: 0x0600178A RID: 6026 RVA: 0x0004B8C4 File Offset: 0x00049AC4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LastIndexOf<T>([Nullable(new byte[] { 0, 1 })] this global::System.Span<T> span, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> value) where T : IEquatable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.LastIndexOf(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), span.Length, Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(value)), value.Length);
			}
			return SpanHelpers.LastIndexOf<T>(MemoryMarshal.GetReference<T>(span), span.Length, MemoryMarshal.GetReference<T>(value), value.Length);
		}

		// Token: 0x0600178B RID: 6027 RVA: 0x0004B938 File Offset: 0x00049B38
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool SequenceEqual<T>([Nullable(new byte[] { 0, 1 })] this global::System.Span<T> span, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> other) where T : IEquatable<T>
		{
			int length = span.Length;
			UIntPtr uintPtr;
			if (default(T) != null && MemoryExtensions.IsTypeComparableAsBytes<T>(out uintPtr))
			{
				return length == other.Length && SpanHelpers.SequenceEqual(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(other)), (UIntPtr)((IntPtr)length * (IntPtr)uintPtr));
			}
			return length == other.Length && SpanHelpers.SequenceEqual<T>(MemoryMarshal.GetReference<T>(span), MemoryMarshal.GetReference<T>(other), length);
		}

		// Token: 0x0600178C RID: 6028 RVA: 0x0004B9B0 File Offset: 0x00049BB0
		public static int SequenceCompareTo<T>([Nullable(new byte[] { 0, 1 })] this global::System.Span<T> span, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> other) where T : IComparable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.SequenceCompareTo(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), span.Length, Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(other)), other.Length);
			}
			if (typeof(T) == typeof(char))
			{
				return SpanHelpers.SequenceCompareTo(Unsafe.As<T, char>(MemoryMarshal.GetReference<T>(span)), span.Length, Unsafe.As<T, char>(MemoryMarshal.GetReference<T>(other)), other.Length);
			}
			return SpanHelpers.SequenceCompareTo<T>(MemoryMarshal.GetReference<T>(span), span.Length, MemoryMarshal.GetReference<T>(other), other.Length);
		}

		// Token: 0x0600178D RID: 6029 RVA: 0x0004BA68 File Offset: 0x00049C68
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static int IndexOf<[Nullable(0)] T>([Nullable(new byte[] { 0, 1 })] this global::System.ReadOnlySpan<T> span, T value) where T : IEquatable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.IndexOf(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), *Unsafe.As<T, byte>(ref value), span.Length);
			}
			if (typeof(T) == typeof(char))
			{
				return SpanHelpers.IndexOf(Unsafe.As<T, char>(MemoryMarshal.GetReference<T>(span)), *Unsafe.As<T, char>(ref value), span.Length);
			}
			return SpanHelpers.IndexOf<T>(MemoryMarshal.GetReference<T>(span), value, span.Length);
		}

		// Token: 0x0600178E RID: 6030 RVA: 0x0004BB00 File Offset: 0x00049D00
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int IndexOf<T>([Nullable(new byte[] { 0, 1 })] this global::System.ReadOnlySpan<T> span, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> value) where T : IEquatable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.IndexOf(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), span.Length, Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(value)), value.Length);
			}
			return SpanHelpers.IndexOf<T>(MemoryMarshal.GetReference<T>(span), span.Length, MemoryMarshal.GetReference<T>(value), value.Length);
		}

		// Token: 0x0600178F RID: 6031 RVA: 0x0004BB74 File Offset: 0x00049D74
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static int LastIndexOf<[Nullable(0)] T>([Nullable(new byte[] { 0, 1 })] this global::System.ReadOnlySpan<T> span, T value) where T : IEquatable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.LastIndexOf(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), *Unsafe.As<T, byte>(ref value), span.Length);
			}
			if (typeof(T) == typeof(char))
			{
				return SpanHelpers.LastIndexOf(Unsafe.As<T, char>(MemoryMarshal.GetReference<T>(span)), *Unsafe.As<T, char>(ref value), span.Length);
			}
			return SpanHelpers.LastIndexOf<T>(MemoryMarshal.GetReference<T>(span), value, span.Length);
		}

		// Token: 0x06001790 RID: 6032 RVA: 0x0004BC0C File Offset: 0x00049E0C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LastIndexOf<T>([Nullable(new byte[] { 0, 1 })] this global::System.ReadOnlySpan<T> span, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> value) where T : IEquatable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.LastIndexOf(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), span.Length, Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(value)), value.Length);
			}
			return SpanHelpers.LastIndexOf<T>(MemoryMarshal.GetReference<T>(span), span.Length, MemoryMarshal.GetReference<T>(value), value.Length);
		}

		// Token: 0x06001791 RID: 6033 RVA: 0x0004BC80 File Offset: 0x00049E80
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static int IndexOfAny<[Nullable(0)] T>([Nullable(new byte[] { 0, 1 })] this global::System.Span<T> span, T value0, T value1) where T : IEquatable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.IndexOfAny(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), *Unsafe.As<T, byte>(ref value0), *Unsafe.As<T, byte>(ref value1), span.Length);
			}
			return SpanHelpers.IndexOfAny<T>(MemoryMarshal.GetReference<T>(span), value0, value1, span.Length);
		}

		// Token: 0x06001792 RID: 6034 RVA: 0x0004BCE4 File Offset: 0x00049EE4
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static int IndexOfAny<[Nullable(0)] T>([Nullable(new byte[] { 0, 1 })] this global::System.Span<T> span, T value0, T value1, T value2) where T : IEquatable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.IndexOfAny(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), *Unsafe.As<T, byte>(ref value0), *Unsafe.As<T, byte>(ref value1), *Unsafe.As<T, byte>(ref value2), span.Length);
			}
			return SpanHelpers.IndexOfAny<T>(MemoryMarshal.GetReference<T>(span), value0, value1, value2, span.Length);
		}

		// Token: 0x06001793 RID: 6035 RVA: 0x0004BD54 File Offset: 0x00049F54
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int IndexOfAny<T>([Nullable(new byte[] { 0, 1 })] this global::System.Span<T> span, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> values) where T : IEquatable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.IndexOfAny(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), span.Length, Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(values)), values.Length);
			}
			return SpanHelpers.IndexOfAny<T>(MemoryMarshal.GetReference<T>(span), span.Length, MemoryMarshal.GetReference<T>(values), values.Length);
		}

		// Token: 0x06001794 RID: 6036 RVA: 0x0004BDC8 File Offset: 0x00049FC8
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static int IndexOfAny<[Nullable(0)] T>([Nullable(new byte[] { 0, 1 })] this global::System.ReadOnlySpan<T> span, T value0, T value1) where T : IEquatable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.IndexOfAny(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), *Unsafe.As<T, byte>(ref value0), *Unsafe.As<T, byte>(ref value1), span.Length);
			}
			return SpanHelpers.IndexOfAny<T>(MemoryMarshal.GetReference<T>(span), value0, value1, span.Length);
		}

		// Token: 0x06001795 RID: 6037 RVA: 0x0004BE2C File Offset: 0x0004A02C
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static int IndexOfAny<[Nullable(0)] T>([Nullable(new byte[] { 0, 1 })] this global::System.ReadOnlySpan<T> span, T value0, T value1, T value2) where T : IEquatable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.IndexOfAny(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), *Unsafe.As<T, byte>(ref value0), *Unsafe.As<T, byte>(ref value1), *Unsafe.As<T, byte>(ref value2), span.Length);
			}
			return SpanHelpers.IndexOfAny<T>(MemoryMarshal.GetReference<T>(span), value0, value1, value2, span.Length);
		}

		// Token: 0x06001796 RID: 6038 RVA: 0x0004BE9C File Offset: 0x0004A09C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int IndexOfAny<T>([Nullable(new byte[] { 0, 1 })] this global::System.ReadOnlySpan<T> span, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> values) where T : IEquatable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.IndexOfAny(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), span.Length, Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(values)), values.Length);
			}
			return SpanHelpers.IndexOfAny<T>(MemoryMarshal.GetReference<T>(span), span.Length, MemoryMarshal.GetReference<T>(values), values.Length);
		}

		// Token: 0x06001797 RID: 6039 RVA: 0x0004BF10 File Offset: 0x0004A110
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static int LastIndexOfAny<[Nullable(0)] T>([Nullable(new byte[] { 0, 1 })] this global::System.Span<T> span, T value0, T value1) where T : IEquatable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.LastIndexOfAny(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), *Unsafe.As<T, byte>(ref value0), *Unsafe.As<T, byte>(ref value1), span.Length);
			}
			return SpanHelpers.LastIndexOfAny<T>(MemoryMarshal.GetReference<T>(span), value0, value1, span.Length);
		}

		// Token: 0x06001798 RID: 6040 RVA: 0x0004BF74 File Offset: 0x0004A174
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static int LastIndexOfAny<[Nullable(0)] T>([Nullable(new byte[] { 0, 1 })] this global::System.Span<T> span, T value0, T value1, T value2) where T : IEquatable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.LastIndexOfAny(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), *Unsafe.As<T, byte>(ref value0), *Unsafe.As<T, byte>(ref value1), *Unsafe.As<T, byte>(ref value2), span.Length);
			}
			return SpanHelpers.LastIndexOfAny<T>(MemoryMarshal.GetReference<T>(span), value0, value1, value2, span.Length);
		}

		// Token: 0x06001799 RID: 6041 RVA: 0x0004BFE4 File Offset: 0x0004A1E4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LastIndexOfAny<T>([Nullable(new byte[] { 0, 1 })] this global::System.Span<T> span, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> values) where T : IEquatable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.LastIndexOfAny(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), span.Length, Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(values)), values.Length);
			}
			return SpanHelpers.LastIndexOfAny<T>(MemoryMarshal.GetReference<T>(span), span.Length, MemoryMarshal.GetReference<T>(values), values.Length);
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x0004C058 File Offset: 0x0004A258
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static int LastIndexOfAny<[Nullable(0)] T>([Nullable(new byte[] { 0, 1 })] this global::System.ReadOnlySpan<T> span, T value0, T value1) where T : IEquatable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.LastIndexOfAny(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), *Unsafe.As<T, byte>(ref value0), *Unsafe.As<T, byte>(ref value1), span.Length);
			}
			return SpanHelpers.LastIndexOfAny<T>(MemoryMarshal.GetReference<T>(span), value0, value1, span.Length);
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x0004C0BC File Offset: 0x0004A2BC
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static int LastIndexOfAny<[Nullable(0)] T>([Nullable(new byte[] { 0, 1 })] this global::System.ReadOnlySpan<T> span, T value0, T value1, T value2) where T : IEquatable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.LastIndexOfAny(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), *Unsafe.As<T, byte>(ref value0), *Unsafe.As<T, byte>(ref value1), *Unsafe.As<T, byte>(ref value2), span.Length);
			}
			return SpanHelpers.LastIndexOfAny<T>(MemoryMarshal.GetReference<T>(span), value0, value1, value2, span.Length);
		}

		// Token: 0x0600179C RID: 6044 RVA: 0x0004C12C File Offset: 0x0004A32C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LastIndexOfAny<T>([Nullable(new byte[] { 0, 1 })] this global::System.ReadOnlySpan<T> span, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> values) where T : IEquatable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.LastIndexOfAny(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), span.Length, Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(values)), values.Length);
			}
			return SpanHelpers.LastIndexOfAny<T>(MemoryMarshal.GetReference<T>(span), span.Length, MemoryMarshal.GetReference<T>(values), values.Length);
		}

		// Token: 0x0600179D RID: 6045 RVA: 0x0004C1A0 File Offset: 0x0004A3A0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool SequenceEqual<T>([Nullable(new byte[] { 0, 1 })] this global::System.ReadOnlySpan<T> span, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> other) where T : IEquatable<T>
		{
			int length = span.Length;
			UIntPtr uintPtr;
			if (default(T) != null && MemoryExtensions.IsTypeComparableAsBytes<T>(out uintPtr))
			{
				return length == other.Length && SpanHelpers.SequenceEqual(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(other)), (UIntPtr)((IntPtr)length * (IntPtr)uintPtr));
			}
			return length == other.Length && SpanHelpers.SequenceEqual<T>(MemoryMarshal.GetReference<T>(span), MemoryMarshal.GetReference<T>(other), length);
		}

		// Token: 0x0600179E RID: 6046 RVA: 0x0004C218 File Offset: 0x0004A418
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int SequenceCompareTo<T>([Nullable(new byte[] { 0, 1 })] this global::System.ReadOnlySpan<T> span, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> other) where T : IComparable<T>
		{
			if (typeof(T) == typeof(byte))
			{
				return SpanHelpers.SequenceCompareTo(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), span.Length, Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(other)), other.Length);
			}
			if (typeof(T) == typeof(char))
			{
				return SpanHelpers.SequenceCompareTo(Unsafe.As<T, char>(MemoryMarshal.GetReference<T>(span)), span.Length, Unsafe.As<T, char>(MemoryMarshal.GetReference<T>(other)), other.Length);
			}
			return SpanHelpers.SequenceCompareTo<T>(MemoryMarshal.GetReference<T>(span), span.Length, MemoryMarshal.GetReference<T>(other), other.Length);
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x0004C2D0 File Offset: 0x0004A4D0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool StartsWith<T>([Nullable(new byte[] { 0, 1 })] this global::System.Span<T> span, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> value) where T : IEquatable<T>
		{
			int length = value.Length;
			UIntPtr uintPtr;
			if (default(T) != null && MemoryExtensions.IsTypeComparableAsBytes<T>(out uintPtr))
			{
				return length <= span.Length && SpanHelpers.SequenceEqual(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(value)), (UIntPtr)((IntPtr)length * (IntPtr)uintPtr));
			}
			return length <= span.Length && SpanHelpers.SequenceEqual<T>(MemoryMarshal.GetReference<T>(span), MemoryMarshal.GetReference<T>(value), length);
		}

		// Token: 0x060017A0 RID: 6048 RVA: 0x0004C348 File Offset: 0x0004A548
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool StartsWith<T>([Nullable(new byte[] { 0, 1 })] this global::System.ReadOnlySpan<T> span, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> value) where T : IEquatable<T>
		{
			int length = value.Length;
			UIntPtr uintPtr;
			if (default(T) != null && MemoryExtensions.IsTypeComparableAsBytes<T>(out uintPtr))
			{
				return length <= span.Length && SpanHelpers.SequenceEqual(Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(span)), Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(value)), (UIntPtr)((IntPtr)length * (IntPtr)uintPtr));
			}
			return length <= span.Length && SpanHelpers.SequenceEqual<T>(MemoryMarshal.GetReference<T>(span), MemoryMarshal.GetReference<T>(value), length);
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x0004C3C0 File Offset: 0x0004A5C0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool EndsWith<T>([Nullable(new byte[] { 0, 1 })] this global::System.Span<T> span, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> value) where T : IEquatable<T>
		{
			int length = span.Length;
			int length2 = value.Length;
			UIntPtr uintPtr;
			if (default(T) != null && MemoryExtensions.IsTypeComparableAsBytes<T>(out uintPtr))
			{
				return length2 <= length && SpanHelpers.SequenceEqual(Unsafe.As<T, byte>(Unsafe.Add<T>(MemoryMarshal.GetReference<T>(span), length - length2)), Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(value)), (UIntPtr)((IntPtr)length2 * (IntPtr)uintPtr));
			}
			return length2 <= length && SpanHelpers.SequenceEqual<T>(Unsafe.Add<T>(MemoryMarshal.GetReference<T>(span), length - length2), MemoryMarshal.GetReference<T>(value), length2);
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x0004C444 File Offset: 0x0004A644
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool EndsWith<T>([Nullable(new byte[] { 0, 1 })] this global::System.ReadOnlySpan<T> span, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> value) where T : IEquatable<T>
		{
			int length = span.Length;
			int length2 = value.Length;
			UIntPtr uintPtr;
			if (default(T) != null && MemoryExtensions.IsTypeComparableAsBytes<T>(out uintPtr))
			{
				return length2 <= length && SpanHelpers.SequenceEqual(Unsafe.As<T, byte>(Unsafe.Add<T>(MemoryMarshal.GetReference<T>(span), length - length2)), Unsafe.As<T, byte>(MemoryMarshal.GetReference<T>(value)), (UIntPtr)((IntPtr)length2 * (IntPtr)uintPtr));
			}
			return length2 <= length && SpanHelpers.SequenceEqual<T>(Unsafe.Add<T>(MemoryMarshal.GetReference<T>(span), length - length2), MemoryMarshal.GetReference<T>(value), length2);
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x0004C4C8 File Offset: 0x0004A6C8
		[NullableContext(2)]
		public static void Reverse<T>([Nullable(new byte[] { 0, 1 })] this global::System.Span<T> span)
		{
			if (span.Length <= 1)
			{
				return;
			}
			ref T ptr = ref MemoryMarshal.GetReference<T>(span);
			ref T ptr2 = ref Unsafe.Add<T>(Unsafe.Add<T>(ref ptr, span.Length), -1);
			do
			{
				T t = ptr;
				ptr = ptr2;
				ptr2 = t;
				ptr = Unsafe.Add<T>(ref ptr, 1);
				ptr2 = Unsafe.Add<T>(ref ptr2, -1);
			}
			while (Unsafe.IsAddressLessThan<T>(ref ptr, ref ptr2));
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x0004C52E File Offset: 0x0004A72E
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: Nullable(new byte[] { 0, 1 })]
		public static global::System.Span<T> AsSpan<T>([Nullable(new byte[] { 2, 1 })] this T[] array)
		{
			return new global::System.Span<T>(array);
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x0004C536 File Offset: 0x0004A736
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: Nullable(new byte[] { 0, 1 })]
		public static global::System.Span<T> AsSpan<T>([Nullable(new byte[] { 2, 1 })] this T[] array, int start, int length)
		{
			return new global::System.Span<T>(array, start, length);
		}

		// Token: 0x060017A6 RID: 6054 RVA: 0x0004C540 File Offset: 0x0004A740
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: Nullable(new byte[] { 0, 1 })]
		public static global::System.Span<T> AsSpan<T>([Nullable(new byte[] { 0, 1 })] this ArraySegment<T> segment)
		{
			return new global::System.Span<T>(segment.Array, segment.Offset, segment.Count);
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x0004C55C File Offset: 0x0004A75C
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: Nullable(new byte[] { 0, 1 })]
		public static global::System.Span<T> AsSpan<T>([Nullable(new byte[] { 0, 1 })] this ArraySegment<T> segment, int start)
		{
			if ((ulong)start > (ulong)((long)segment.Count))
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
			}
			return new global::System.Span<T>(segment.Array, segment.Offset + start, segment.Count - start);
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x0004C58E File Offset: 0x0004A78E
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: Nullable(new byte[] { 0, 1 })]
		public static global::System.Span<T> AsSpan<T>([Nullable(new byte[] { 0, 1 })] this ArraySegment<T> segment, int start, int length)
		{
			if ((ulong)start > (ulong)((long)segment.Count))
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
			}
			if ((ulong)length > (ulong)((long)(segment.Count - start)))
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.length);
			}
			return new global::System.Span<T>(segment.Array, segment.Offset + start, length);
		}

		// Token: 0x060017A9 RID: 6057 RVA: 0x0004C5CC File Offset: 0x0004A7CC
		[NullableContext(2)]
		[return: Nullable(new byte[] { 0, 1 })]
		public static global::System.Memory<T> AsMemory<T>([Nullable(new byte[] { 2, 1 })] this T[] array)
		{
			return new global::System.Memory<T>(array);
		}

		// Token: 0x060017AA RID: 6058 RVA: 0x0004C5D4 File Offset: 0x0004A7D4
		[NullableContext(2)]
		[return: Nullable(new byte[] { 0, 1 })]
		public static global::System.Memory<T> AsMemory<T>([Nullable(new byte[] { 2, 1 })] this T[] array, int start)
		{
			return new global::System.Memory<T>(array, start);
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x0004C5DD File Offset: 0x0004A7DD
		[NullableContext(2)]
		[return: Nullable(new byte[] { 0, 1 })]
		public static global::System.Memory<T> AsMemory<T>([Nullable(new byte[] { 2, 1 })] this T[] array, int start, int length)
		{
			return new global::System.Memory<T>(array, start, length);
		}

		// Token: 0x060017AC RID: 6060 RVA: 0x0004C5E7 File Offset: 0x0004A7E7
		[NullableContext(2)]
		[return: Nullable(new byte[] { 0, 1 })]
		public static global::System.Memory<T> AsMemory<T>([Nullable(new byte[] { 0, 1 })] this ArraySegment<T> segment)
		{
			return new global::System.Memory<T>(segment.Array, segment.Offset, segment.Count);
		}

		// Token: 0x060017AD RID: 6061 RVA: 0x0004C603 File Offset: 0x0004A803
		[NullableContext(2)]
		[return: Nullable(new byte[] { 0, 1 })]
		public static global::System.Memory<T> AsMemory<T>([Nullable(new byte[] { 0, 1 })] this ArraySegment<T> segment, int start)
		{
			if ((ulong)start > (ulong)((long)segment.Count))
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
			}
			return new global::System.Memory<T>(segment.Array, segment.Offset + start, segment.Count - start);
		}

		// Token: 0x060017AE RID: 6062 RVA: 0x0004C635 File Offset: 0x0004A835
		[NullableContext(2)]
		[return: Nullable(new byte[] { 0, 1 })]
		public static global::System.Memory<T> AsMemory<T>([Nullable(new byte[] { 0, 1 })] this ArraySegment<T> segment, int start, int length)
		{
			if ((ulong)start > (ulong)((long)segment.Count))
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
			}
			if ((ulong)length > (ulong)((long)(segment.Count - start)))
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.length);
			}
			return new global::System.Memory<T>(segment.Array, segment.Offset + start, length);
		}

		// Token: 0x060017AF RID: 6063 RVA: 0x0004C674 File Offset: 0x0004A874
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CopyTo<T>([Nullable(new byte[] { 2, 1 })] this T[] source, [Nullable(new byte[] { 0, 1 })] global::System.Span<T> destination)
		{
			new global::System.ReadOnlySpan<T>(source).CopyTo(destination);
		}

		// Token: 0x060017B0 RID: 6064 RVA: 0x0004C690 File Offset: 0x0004A890
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CopyTo<T>([Nullable(new byte[] { 2, 1 })] this T[] source, [Nullable(new byte[] { 0, 1 })] global::System.Memory<T> destination)
		{
			source.CopyTo<T>(destination.Span);
		}

		// Token: 0x060017B1 RID: 6065 RVA: 0x0004C69F File Offset: 0x0004A89F
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool Overlaps<T>([Nullable(new byte[] { 0, 1 })] this global::System.Span<T> span, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> other)
		{
			return span.Overlaps<T>(other);
		}

		// Token: 0x060017B2 RID: 6066 RVA: 0x0004C6AD File Offset: 0x0004A8AD
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool Overlaps<T>([Nullable(new byte[] { 0, 1 })] this global::System.Span<T> span, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> other, out int elementOffset)
		{
			return span.Overlaps<T>(other, out elementOffset);
		}

		// Token: 0x060017B3 RID: 6067 RVA: 0x0004C6BC File Offset: 0x0004A8BC
		[NullableContext(2)]
		public static bool Overlaps<T>([Nullable(new byte[] { 0, 1 })] this global::System.ReadOnlySpan<T> span, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> other)
		{
			if (span.IsEmpty || other.IsEmpty)
			{
				return false;
			}
			IntPtr intPtr = Unsafe.ByteOffset<T>(MemoryMarshal.GetReference<T>(span), MemoryMarshal.GetReference<T>(other));
			if (Unsafe.SizeOf<IntPtr>() == 4)
			{
				return (int)intPtr < span.Length * Unsafe.SizeOf<T>() || (int)intPtr > -(other.Length * Unsafe.SizeOf<T>());
			}
			return (long)intPtr < (long)span.Length * (long)Unsafe.SizeOf<T>() || (long)intPtr > -((long)other.Length * (long)Unsafe.SizeOf<T>());
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x0004C758 File Offset: 0x0004A958
		[NullableContext(2)]
		public static bool Overlaps<T>([Nullable(new byte[] { 0, 1 })] this global::System.ReadOnlySpan<T> span, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> other, out int elementOffset)
		{
			if (span.IsEmpty || other.IsEmpty)
			{
				elementOffset = 0;
				return false;
			}
			IntPtr intPtr = Unsafe.ByteOffset<T>(MemoryMarshal.GetReference<T>(span), MemoryMarshal.GetReference<T>(other));
			if (Unsafe.SizeOf<IntPtr>() == 4)
			{
				if ((int)intPtr < span.Length * Unsafe.SizeOf<T>() || (int)intPtr > -(other.Length * Unsafe.SizeOf<T>()))
				{
					if ((int)intPtr % Unsafe.SizeOf<T>() != 0)
					{
						ThrowHelper.ThrowArgumentException_OverlapAlignmentMismatch();
					}
					elementOffset = (int)intPtr / Unsafe.SizeOf<T>();
					return true;
				}
				elementOffset = 0;
				return false;
			}
			else
			{
				if ((long)intPtr < (long)span.Length * (long)Unsafe.SizeOf<T>() || (long)intPtr > -((long)other.Length * (long)Unsafe.SizeOf<T>()))
				{
					if ((long)intPtr % (long)Unsafe.SizeOf<T>() != 0L)
					{
						ThrowHelper.ThrowArgumentException_OverlapAlignmentMismatch();
					}
					elementOffset = (int)((long)intPtr / (long)Unsafe.SizeOf<T>());
					return true;
				}
				elementOffset = 0;
				return false;
			}
		}

		// Token: 0x060017B5 RID: 6069 RVA: 0x0004C842 File Offset: 0x0004AA42
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int BinarySearch<[Nullable(2)] T>([Nullable(new byte[] { 0, 1 })] this global::System.Span<T> span, IComparable<T> comparable)
		{
			return span.BinarySearch(comparable);
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x0004C84B File Offset: 0x0004AA4B
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int BinarySearch<[Nullable(2)] T, [Nullable(0)] TComparable>([Nullable(new byte[] { 0, 1 })] this global::System.Span<T> span, TComparable comparable) where TComparable : IComparable<T>
		{
			return span.BinarySearch(comparable);
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x0004C859 File Offset: 0x0004AA59
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int BinarySearch<[Nullable(2)] T, [Nullable(0)] TComparer>([Nullable(new byte[] { 0, 1 })] this global::System.Span<T> span, T value, TComparer comparer) where TComparer : IComparer<T>
		{
			return span.BinarySearch(value, comparer);
		}

		// Token: 0x060017B8 RID: 6072 RVA: 0x0004C868 File Offset: 0x0004AA68
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int BinarySearch<[Nullable(2)] T>([Nullable(new byte[] { 0, 1 })] this global::System.ReadOnlySpan<T> span, IComparable<T> comparable)
		{
			return span.BinarySearch(comparable);
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x0004C871 File Offset: 0x0004AA71
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int BinarySearch<[Nullable(2)] T, [Nullable(0)] TComparable>([Nullable(new byte[] { 0, 1 })] this global::System.ReadOnlySpan<T> span, TComparable comparable) where TComparable : IComparable<T>
		{
			return span.BinarySearch(comparable);
		}

		// Token: 0x060017BA RID: 6074 RVA: 0x0004C87C File Offset: 0x0004AA7C
		[NullableContext(1)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int BinarySearch<[Nullable(2)] T, [Nullable(0)] TComparer>([Nullable(new byte[] { 0, 1 })] this global::System.ReadOnlySpan<T> span, T value, TComparer comparer) where TComparer : IComparer<T>
		{
			if (comparer == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.comparer);
			}
			SpanHelpers.ComparerComparable<T, TComparer> comparerComparable = new SpanHelpers.ComparerComparable<T, TComparer>(value, comparer);
			return span.BinarySearch(comparerComparable);
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x0004C8A8 File Offset: 0x0004AAA8
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool IsTypeComparableAsBytes<T>([NativeInteger] out UIntPtr size)
		{
			if (typeof(T) == typeof(byte) || typeof(T) == typeof(sbyte))
			{
				size = (UIntPtr)((IntPtr)1);
				return true;
			}
			if (typeof(T) == typeof(char) || typeof(T) == typeof(short) || typeof(T) == typeof(ushort))
			{
				size = (UIntPtr)((IntPtr)2);
				return true;
			}
			if (typeof(T) == typeof(int) || typeof(T) == typeof(uint))
			{
				size = (UIntPtr)((IntPtr)4);
				return true;
			}
			if (typeof(T) == typeof(long) || typeof(T) == typeof(ulong))
			{
				size = (UIntPtr)((IntPtr)8);
				return true;
			}
			size = (UIntPtr)((IntPtr)0);
			return false;
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x0004C9C5 File Offset: 0x0004ABC5
		[NullableContext(2)]
		[return: Nullable(new byte[] { 0, 1 })]
		public static global::System.Span<T> AsSpan<T>([Nullable(new byte[] { 2, 1 })] this T[] array, int start)
		{
			return global::System.Span<T>.Create(array, start);
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x0004C9CE File Offset: 0x0004ABCE
		public static bool Contains(this global::System.ReadOnlySpan<char> span, global::System.ReadOnlySpan<char> value, StringComparison comparisonType)
		{
			return span.IndexOf(value, comparisonType) >= 0;
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x0004C9E0 File Offset: 0x0004ABE0
		public static bool Equals(this global::System.ReadOnlySpan<char> span, global::System.ReadOnlySpan<char> other, StringComparison comparisonType)
		{
			if (comparisonType == StringComparison.Ordinal)
			{
				return span.SequenceEqual<char>(other);
			}
			if (comparisonType == StringComparison.OrdinalIgnoreCase)
			{
				return span.Length == other.Length && MemoryExtensions.EqualsOrdinalIgnoreCase(span, other);
			}
			return span.ToString().Equals(other.ToString(), comparisonType);
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x0004CA37 File Offset: 0x0004AC37
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool EqualsOrdinalIgnoreCase(global::System.ReadOnlySpan<char> span, global::System.ReadOnlySpan<char> other)
		{
			return other.Length == 0 || MemoryExtensions.CompareToOrdinalIgnoreCase(span, other) == 0;
		}

		// Token: 0x060017C0 RID: 6080 RVA: 0x0004CA4E File Offset: 0x0004AC4E
		public static int CompareTo(this global::System.ReadOnlySpan<char> span, global::System.ReadOnlySpan<char> other, StringComparison comparisonType)
		{
			if (comparisonType == StringComparison.Ordinal)
			{
				return span.SequenceCompareTo<char>(other);
			}
			if (comparisonType == StringComparison.OrdinalIgnoreCase)
			{
				return MemoryExtensions.CompareToOrdinalIgnoreCase(span, other);
			}
			return string.Compare(span.ToString(), other.ToString(), comparisonType);
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x0004CA88 File Offset: 0x0004AC88
		private unsafe static int CompareToOrdinalIgnoreCase(global::System.ReadOnlySpan<char> strA, global::System.ReadOnlySpan<char> strB)
		{
			int num = Math.Min(strA.Length, strB.Length);
			int num2 = num;
			fixed (char* reference = MemoryMarshal.GetReference<char>(strA))
			{
				char* ptr = reference;
				fixed (char* reference2 = MemoryMarshal.GetReference<char>(strB))
				{
					char* ptr2 = reference2;
					char* ptr3 = ptr;
					char* ptr4 = ptr2;
					while (num != 0 && *ptr3 <= '\u007f' && *ptr4 <= '\u007f')
					{
						int num3 = (int)(*ptr3);
						int num4 = (int)(*ptr4);
						if (num3 == num4)
						{
							ptr3++;
							ptr4++;
							num--;
						}
						else
						{
							if (num3 - 97 <= 25)
							{
								num3 -= 32;
							}
							if (num4 - 97 <= 25)
							{
								num4 -= 32;
							}
							if (num3 != num4)
							{
								return num3 - num4;
							}
							ptr3++;
							ptr4++;
							num--;
						}
					}
					if (num == 0)
					{
						return strA.Length - strB.Length;
					}
					num2 -= num;
					return string.Compare(strA.Slice(num2).ToString(), strB.Slice(num2).ToString(), StringComparison.OrdinalIgnoreCase);
				}
			}
		}

		// Token: 0x060017C2 RID: 6082 RVA: 0x0004CB81 File Offset: 0x0004AD81
		public static int IndexOf(this global::System.ReadOnlySpan<char> span, global::System.ReadOnlySpan<char> value, StringComparison comparisonType)
		{
			if (comparisonType == StringComparison.Ordinal)
			{
				return span.IndexOf<char>(value);
			}
			return span.ToString().IndexOf(value.ToString(), comparisonType);
		}

		// Token: 0x060017C3 RID: 6083 RVA: 0x0004CBB0 File Offset: 0x0004ADB0
		public static int ToLower(this global::System.ReadOnlySpan<char> source, global::System.Span<char> destination, [Nullable(1)] CultureInfo culture)
		{
			ThrowHelper.ThrowIfArgumentNull(culture, ExceptionArgument.culture);
			if (destination.Length < source.Length)
			{
				return -1;
			}
			string text = source.ToString();
			culture.TextInfo.ToLower(text).AsSpan().CopyTo(destination);
			return source.Length;
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x0004CC06 File Offset: 0x0004AE06
		public static int ToLowerInvariant(this global::System.ReadOnlySpan<char> source, global::System.Span<char> destination)
		{
			return source.ToLower(destination, CultureInfo.InvariantCulture);
		}

		// Token: 0x060017C5 RID: 6085 RVA: 0x0004CC14 File Offset: 0x0004AE14
		public static int ToUpper(this global::System.ReadOnlySpan<char> source, global::System.Span<char> destination, [Nullable(1)] CultureInfo culture)
		{
			ThrowHelper.ThrowIfArgumentNull(culture, ExceptionArgument.culture);
			if (destination.Length < source.Length)
			{
				return -1;
			}
			string text = source.ToString();
			culture.TextInfo.ToUpper(text).AsSpan().CopyTo(destination);
			return source.Length;
		}

		// Token: 0x060017C6 RID: 6086 RVA: 0x0004CC6A File Offset: 0x0004AE6A
		public static int ToUpperInvariant(this global::System.ReadOnlySpan<char> source, global::System.Span<char> destination)
		{
			return source.ToUpper(destination, CultureInfo.InvariantCulture);
		}

		// Token: 0x060017C7 RID: 6087 RVA: 0x0004CC78 File Offset: 0x0004AE78
		public static bool EndsWith(this global::System.ReadOnlySpan<char> span, global::System.ReadOnlySpan<char> value, StringComparison comparisonType)
		{
			if (comparisonType == StringComparison.Ordinal)
			{
				return span.EndsWith<char>(value);
			}
			if (comparisonType == StringComparison.OrdinalIgnoreCase)
			{
				return value.Length <= span.Length && MemoryExtensions.EqualsOrdinalIgnoreCase(span.Slice(span.Length - value.Length), value);
			}
			string text = span.ToString();
			string text2 = value.ToString();
			return text.EndsWith(text2, comparisonType);
		}

		// Token: 0x060017C8 RID: 6088 RVA: 0x0004CCE8 File Offset: 0x0004AEE8
		public static bool StartsWith(this global::System.ReadOnlySpan<char> span, global::System.ReadOnlySpan<char> value, StringComparison comparisonType)
		{
			if (comparisonType == StringComparison.Ordinal)
			{
				return span.StartsWith<char>(value);
			}
			if (comparisonType == StringComparison.OrdinalIgnoreCase)
			{
				return value.Length <= span.Length && MemoryExtensions.EqualsOrdinalIgnoreCase(span.Slice(0, value.Length), value);
			}
			string text = span.ToString();
			string text2 = value.ToString();
			return text.StartsWith(text2, comparisonType);
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x0004CD50 File Offset: 0x0004AF50
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static global::System.ReadOnlySpan<char> AsSpan([Nullable(2)] this string text)
		{
			if (text == null)
			{
				return default(global::System.ReadOnlySpan<char>);
			}
			return new global::System.ReadOnlySpan<char>(text, (IntPtr)RuntimeHelpers.OffsetToStringData, text.Length);
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x0004CD7C File Offset: 0x0004AF7C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static global::System.ReadOnlySpan<char> AsSpan([Nullable(2)] this string text, int start)
		{
			if (text == null)
			{
				if (start != 0)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
				}
				return default(global::System.ReadOnlySpan<char>);
			}
			if (start > text.Length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
			}
			return new global::System.ReadOnlySpan<char>(text, (IntPtr)RuntimeHelpers.OffsetToStringData + (IntPtr)(start * 2), text.Length - start);
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x0004CDC8 File Offset: 0x0004AFC8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static global::System.ReadOnlySpan<char> AsSpan([Nullable(2)] this string text, int start, int length)
		{
			if (text == null)
			{
				if (start != 0 || length != 0)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
				}
				return default(global::System.ReadOnlySpan<char>);
			}
			if (start > text.Length || length > text.Length - start)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
			}
			return new global::System.ReadOnlySpan<char>(text, (IntPtr)RuntimeHelpers.OffsetToStringData + (IntPtr)(start * 2), length);
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x0004CE1C File Offset: 0x0004B01C
		public static global::System.ReadOnlyMemory<char> AsMemory([Nullable(2)] this string text)
		{
			if (text == null)
			{
				return default(global::System.ReadOnlyMemory<char>);
			}
			return new global::System.ReadOnlyMemory<char>(text, 0, text.Length);
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x0004CE44 File Offset: 0x0004B044
		public static global::System.ReadOnlyMemory<char> AsMemory([Nullable(2)] this string text, int start)
		{
			if (text == null)
			{
				if (start != 0)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
				}
				return default(global::System.ReadOnlyMemory<char>);
			}
			if (start > text.Length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
			}
			return new global::System.ReadOnlyMemory<char>(text, start, text.Length - start);
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x0004CE88 File Offset: 0x0004B088
		public static global::System.ReadOnlyMemory<char> AsMemory([Nullable(2)] this string text, int start, int length)
		{
			if (text == null)
			{
				if (start != 0 || length != 0)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
				}
				return default(global::System.ReadOnlyMemory<char>);
			}
			if (start > text.Length || length > text.Length - start)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.start);
			}
			return new global::System.ReadOnlyMemory<char>(text, start, length);
		}
	}
}
