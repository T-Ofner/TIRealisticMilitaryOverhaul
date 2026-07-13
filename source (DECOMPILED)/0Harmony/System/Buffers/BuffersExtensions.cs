using System;
using System.Runtime.CompilerServices;

namespace System.Buffers
{
	// Token: 0x02000470 RID: 1136
	[NullableContext(1)]
	[Nullable(0)]
	internal static class BuffersExtensions
	{
		// Token: 0x060018E1 RID: 6369 RVA: 0x00051C10 File Offset: 0x0004FE10
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static SequencePosition? PositionOf<[Nullable(0)] T>([Nullable(new byte[] { 0, 1 })] this ReadOnlySequence<T> source, T value) where T : IEquatable<T>
		{
			if (!source.IsSingleSegment)
			{
				return BuffersExtensions.PositionOfMultiSegment<T>(in source, value);
			}
			int num = source.First.Span.IndexOf(value);
			if (num != -1)
			{
				return new SequencePosition?(source.GetPosition((long)num));
			}
			return null;
		}

		// Token: 0x060018E2 RID: 6370 RVA: 0x00051C60 File Offset: 0x0004FE60
		private static SequencePosition? PositionOfMultiSegment<[Nullable(0)] T>([Nullable(new byte[] { 0, 1 })] in ReadOnlySequence<T> source, T value) where T : IEquatable<T>
		{
			SequencePosition start = source.Start;
			SequencePosition sequencePosition = start;
			global::System.ReadOnlyMemory<T> readOnlyMemory;
			while (source.TryGet(ref start, out readOnlyMemory, true))
			{
				int num = readOnlyMemory.Span.IndexOf(value);
				if (num != -1)
				{
					return new SequencePosition?(source.GetPosition((long)num, sequencePosition));
				}
				if (start.GetObject() == null)
				{
					break;
				}
				sequencePosition = start;
			}
			return null;
		}

		// Token: 0x060018E3 RID: 6371 RVA: 0x00051CBC File Offset: 0x0004FEBC
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CopyTo<T>([Nullable(new byte[] { 0, 1 })] this ReadOnlySequence<T> source, [Nullable(new byte[] { 0, 1 })] global::System.Span<T> destination)
		{
			if (source.Length > (long)destination.Length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.destination);
			}
			if (source.IsSingleSegment)
			{
				source.First.Span.CopyTo(destination);
				return;
			}
			BuffersExtensions.CopyToMultiSegment<T>(in source, destination);
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x00051D08 File Offset: 0x0004FF08
		[NullableContext(2)]
		private static void CopyToMultiSegment<T>([Nullable(new byte[] { 0, 1 })] in ReadOnlySequence<T> sequence, [Nullable(new byte[] { 0, 1 })] global::System.Span<T> destination)
		{
			SequencePosition start = sequence.Start;
			global::System.ReadOnlyMemory<T> readOnlyMemory;
			while (sequence.TryGet(ref start, out readOnlyMemory, true))
			{
				global::System.ReadOnlySpan<T> span = readOnlyMemory.Span;
				span.CopyTo(destination);
				if (start.GetObject() == null)
				{
					break;
				}
				destination = destination.Slice(span.Length);
			}
		}

		// Token: 0x060018E5 RID: 6373 RVA: 0x00051D54 File Offset: 0x0004FF54
		public static T[] ToArray<[Nullable(2)] T>([Nullable(new byte[] { 0, 1 })] this ReadOnlySequence<T> sequence)
		{
			T[] array = new T[sequence.Length];
			(in sequence).CopyTo<T>(array);
			return array;
		}

		// Token: 0x060018E6 RID: 6374 RVA: 0x00051D7C File Offset: 0x0004FF7C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Write<[Nullable(2)] T>(this IBufferWriter<T> writer, [Nullable(new byte[] { 0, 1 })] global::System.ReadOnlySpan<T> value)
		{
			ThrowHelper.ThrowIfArgumentNull(writer, "writer", null);
			global::System.Span<T> span = writer.GetSpan(0);
			if (value.Length <= span.Length)
			{
				value.CopyTo(span);
				writer.Advance(value.Length);
				return;
			}
			BuffersExtensions.WriteMultiSegment<T>(writer, in value, span);
		}

		// Token: 0x060018E7 RID: 6375 RVA: 0x00051DCC File Offset: 0x0004FFCC
		private static void WriteMultiSegment<[Nullable(2)] T>(IBufferWriter<T> writer, [Nullable(new byte[] { 0, 1 })] in global::System.ReadOnlySpan<T> source, [Nullable(new byte[] { 0, 1 })] global::System.Span<T> destination)
		{
			global::System.ReadOnlySpan<T> readOnlySpan = source;
			for (;;)
			{
				int num = Math.Min(destination.Length, readOnlySpan.Length);
				readOnlySpan.Slice(0, num).CopyTo(destination);
				writer.Advance(num);
				readOnlySpan = readOnlySpan.Slice(num);
				if (readOnlySpan.Length <= 0)
				{
					break;
				}
				destination = writer.GetSpan(readOnlySpan.Length);
			}
		}
	}
}
