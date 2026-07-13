using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200048B RID: 1163
	[NullableContext(2)]
	[Nullable(0)]
	internal static class SequenceMarshal
	{
		// Token: 0x06001997 RID: 6551 RVA: 0x000542DB File Offset: 0x000524DB
		public static bool TryGetReadOnlySequenceSegment<T>([Nullable(new byte[] { 0, 1 })] ReadOnlySequence<T> sequence, [Nullable(new byte[] { 2, 1 })] out ReadOnlySequenceSegment<T> startSegment, out int startIndex, [Nullable(new byte[] { 2, 1 })] out ReadOnlySequenceSegment<T> endSegment, out int endIndex)
		{
			return sequence.TryGetReadOnlySequenceSegment(out startSegment, out startIndex, out endSegment, out endIndex);
		}

		// Token: 0x06001998 RID: 6552 RVA: 0x000542E9 File Offset: 0x000524E9
		public static bool TryGetArray<T>([Nullable(new byte[] { 0, 1 })] ReadOnlySequence<T> sequence, [Nullable(new byte[] { 0, 1 })] out ArraySegment<T> segment)
		{
			return sequence.TryGetArray(out segment);
		}

		// Token: 0x06001999 RID: 6553 RVA: 0x000542F3 File Offset: 0x000524F3
		public static bool TryGetReadOnlyMemory<T>([Nullable(new byte[] { 0, 1 })] ReadOnlySequence<T> sequence, [Nullable(new byte[] { 0, 1 })] out global::System.ReadOnlyMemory<T> memory)
		{
			if (!sequence.IsSingleSegment)
			{
				memory = default(global::System.ReadOnlyMemory<T>);
				return false;
			}
			memory = sequence.First;
			return true;
		}

		// Token: 0x0600199A RID: 6554 RVA: 0x00054315 File Offset: 0x00052515
		[NullableContext(0)]
		internal static bool TryGetString(ReadOnlySequence<char> sequence, [Nullable(1)] [<1c2fb156-e9ba-45cc-af54-d5335bdb59af>MaybeNullWhen(false)] out string text, out int start, out int length)
		{
			return sequence.TryGetString(out text, out start, out length);
		}
	}
}
