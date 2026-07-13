using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000462 RID: 1122
	[NullableContext(1)]
	[Nullable(0)]
	internal static class ThrowHelper
	{
		// Token: 0x06001853 RID: 6227 RVA: 0x000510B4 File Offset: 0x0004F2B4
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static void ThrowIfArgumentNull([<1c2fb156-e9ba-45cc-af54-d5335bdb59af>NotNull] object obj, ExceptionArgument argument)
		{
			if (obj == null)
			{
				ThrowHelper.ThrowArgumentNullException(argument);
			}
		}

		// Token: 0x06001854 RID: 6228 RVA: 0x000510BF File Offset: 0x0004F2BF
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static void ThrowIfArgumentNull([<1c2fb156-e9ba-45cc-af54-d5335bdb59af>NotNull] object obj, [Nullable(1)] string argument, string message = null)
		{
			if (obj == null)
			{
				ThrowHelper.ThrowArgumentNullException(argument, message);
			}
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x000510CB File Offset: 0x0004F2CB
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowArgumentNullException(ExceptionArgument argument)
		{
			throw ThrowHelper.CreateArgumentNullException(argument);
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x000510D3 File Offset: 0x0004F2D3
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowArgumentNullException(string argument, [Nullable(2)] string message = null)
		{
			throw ThrowHelper.CreateArgumentNullException(argument, message);
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x000510DC File Offset: 0x0004F2DC
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateArgumentNullException(ExceptionArgument argument)
		{
			return ThrowHelper.CreateArgumentNullException(argument.ToString(), null);
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x000510F1 File Offset: 0x0004F2F1
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateArgumentNullException(string argument, [Nullable(2)] string message = null)
		{
			return new ArgumentNullException(argument, message);
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x000510FA File Offset: 0x0004F2FA
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowArrayTypeMismatchException()
		{
			throw ThrowHelper.CreateArrayTypeMismatchException();
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x00051101 File Offset: 0x0004F301
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateArrayTypeMismatchException()
		{
			return new ArrayTypeMismatchException();
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x00051108 File Offset: 0x0004F308
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowArgumentException_InvalidTypeWithPointersNotSupported(Type type)
		{
			throw ThrowHelper.CreateArgumentException_InvalidTypeWithPointersNotSupported(type);
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x00051110 File Offset: 0x0004F310
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateArgumentException_InvalidTypeWithPointersNotSupported(Type type)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 1);
			defaultInterpolatedStringHandler.AppendLiteral("Type ");
			defaultInterpolatedStringHandler.AppendFormatted<Type>(type);
			defaultInterpolatedStringHandler.AppendLiteral(" with managed pointers cannot be used in a Span");
			return new ArgumentException(defaultInterpolatedStringHandler.ToStringAndClear());
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x00051153 File Offset: 0x0004F353
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowArgumentException_DestinationTooShort()
		{
			throw ThrowHelper.CreateArgumentException_DestinationTooShort();
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x0005115A File Offset: 0x0004F35A
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateArgumentException_DestinationTooShort()
		{
			return new ArgumentException("Destination too short");
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x00051166 File Offset: 0x0004F366
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowArgumentException(string message, [Nullable(2)] string argument = null)
		{
			throw ThrowHelper.CreateArgumentException(message, argument);
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x0005116F File Offset: 0x0004F36F
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateArgumentException(string message, [Nullable(2)] string argument)
		{
			return new ArgumentException(message, argument ?? "");
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x00051181 File Offset: 0x0004F381
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowIndexOutOfRangeException()
		{
			throw ThrowHelper.CreateIndexOutOfRangeException();
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x00051188 File Offset: 0x0004F388
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateIndexOutOfRangeException()
		{
			return new IndexOutOfRangeException();
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x0005118F File Offset: 0x0004F38F
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException()
		{
			throw ThrowHelper.CreateArgumentOutOfRangeException();
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x00051196 File Offset: 0x0004F396
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateArgumentOutOfRangeException()
		{
			return new ArgumentOutOfRangeException();
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x0005119D File Offset: 0x0004F39D
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument)
		{
			throw ThrowHelper.CreateArgumentOutOfRangeException(argument);
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x000511A5 File Offset: 0x0004F3A5
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateArgumentOutOfRangeException(ExceptionArgument argument)
		{
			return new ArgumentOutOfRangeException(argument.ToString());
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x000511B9 File Offset: 0x0004F3B9
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException_PrecisionTooLarge()
		{
			throw ThrowHelper.CreateArgumentOutOfRangeException_PrecisionTooLarge();
		}

		// Token: 0x06001868 RID: 6248 RVA: 0x000511C0 File Offset: 0x0004F3C0
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateArgumentOutOfRangeException_PrecisionTooLarge()
		{
			string text = "precision";
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 1);
			defaultInterpolatedStringHandler.AppendLiteral("Precision too large (max: ");
			defaultInterpolatedStringHandler.AppendFormatted<byte>(99);
			defaultInterpolatedStringHandler.AppendLiteral(")");
			return new ArgumentOutOfRangeException(text, defaultInterpolatedStringHandler.ToStringAndClear());
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x00051209 File Offset: 0x0004F409
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException_SymbolDoesNotFit()
		{
			throw ThrowHelper.CreateArgumentOutOfRangeException_SymbolDoesNotFit();
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x00051210 File Offset: 0x0004F410
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateArgumentOutOfRangeException_SymbolDoesNotFit()
		{
			return new ArgumentOutOfRangeException("symbol", "Bad format specifier");
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x00051221 File Offset: 0x0004F421
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowInvalidOperationException()
		{
			throw ThrowHelper.CreateInvalidOperationException();
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x00051228 File Offset: 0x0004F428
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateInvalidOperationException()
		{
			return new InvalidOperationException();
		}

		// Token: 0x0600186D RID: 6253 RVA: 0x0005122F File Offset: 0x0004F42F
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowInvalidOperationException_OutstandingReferences()
		{
			throw ThrowHelper.CreateInvalidOperationException_OutstandingReferences();
		}

		// Token: 0x0600186E RID: 6254 RVA: 0x00051236 File Offset: 0x0004F436
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateInvalidOperationException_OutstandingReferences()
		{
			return new InvalidOperationException("Outstanding references");
		}

		// Token: 0x0600186F RID: 6255 RVA: 0x00051242 File Offset: 0x0004F442
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowInvalidOperationException_UnexpectedSegmentType()
		{
			throw ThrowHelper.CreateInvalidOperationException_UnexpectedSegmentType();
		}

		// Token: 0x06001870 RID: 6256 RVA: 0x00051249 File Offset: 0x0004F449
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateInvalidOperationException_UnexpectedSegmentType()
		{
			return new InvalidOperationException("Unexpected segment type");
		}

		// Token: 0x06001871 RID: 6257 RVA: 0x00051255 File Offset: 0x0004F455
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowInvalidOperationException_EndPositionNotReached()
		{
			throw ThrowHelper.CreateInvalidOperationException_EndPositionNotReached();
		}

		// Token: 0x06001872 RID: 6258 RVA: 0x0005125C File Offset: 0x0004F45C
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateInvalidOperationException_EndPositionNotReached()
		{
			return new InvalidOperationException("End position not reached");
		}

		// Token: 0x06001873 RID: 6259 RVA: 0x00051268 File Offset: 0x0004F468
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException_PositionOutOfRange()
		{
			throw ThrowHelper.CreateArgumentOutOfRangeException_PositionOutOfRange();
		}

		// Token: 0x06001874 RID: 6260 RVA: 0x0005126F File Offset: 0x0004F46F
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateArgumentOutOfRangeException_PositionOutOfRange()
		{
			return new ArgumentOutOfRangeException("position");
		}

		// Token: 0x06001875 RID: 6261 RVA: 0x0005127B File Offset: 0x0004F47B
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException_OffsetOutOfRange()
		{
			throw ThrowHelper.CreateArgumentOutOfRangeException_OffsetOutOfRange();
		}

		// Token: 0x06001876 RID: 6262 RVA: 0x00051282 File Offset: 0x0004F482
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateArgumentOutOfRangeException_OffsetOutOfRange()
		{
			return new ArgumentOutOfRangeException("offset");
		}

		// Token: 0x06001877 RID: 6263 RVA: 0x0005128E File Offset: 0x0004F48E
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowObjectDisposedException_ArrayMemoryPoolBuffer()
		{
			throw ThrowHelper.CreateObjectDisposedException_ArrayMemoryPoolBuffer();
		}

		// Token: 0x06001878 RID: 6264 RVA: 0x00051295 File Offset: 0x0004F495
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateObjectDisposedException_ArrayMemoryPoolBuffer()
		{
			return new ObjectDisposedException("ArrayMemoryPoolBuffer");
		}

		// Token: 0x06001879 RID: 6265 RVA: 0x000512A1 File Offset: 0x0004F4A1
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowFormatException_BadFormatSpecifier()
		{
			throw ThrowHelper.CreateFormatException_BadFormatSpecifier();
		}

		// Token: 0x0600187A RID: 6266 RVA: 0x000512A8 File Offset: 0x0004F4A8
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateFormatException_BadFormatSpecifier()
		{
			return new FormatException("Bad format specifier");
		}

		// Token: 0x0600187B RID: 6267 RVA: 0x000512B4 File Offset: 0x0004F4B4
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowArgumentException_OverlapAlignmentMismatch()
		{
			throw ThrowHelper.CreateArgumentException_OverlapAlignmentMismatch();
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x000512BB File Offset: 0x0004F4BB
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateArgumentException_OverlapAlignmentMismatch()
		{
			return new ArgumentException("Overlap alignment mismatch");
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x000512C7 File Offset: 0x0004F4C7
		[NullableContext(2)]
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowNotSupportedException(string msg = null)
		{
			throw ThrowHelper.CreateThrowNotSupportedException(msg);
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x000512CF File Offset: 0x0004F4CF
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateThrowNotSupportedException([Nullable(2)] string msg)
		{
			return new NotSupportedException();
		}

		// Token: 0x0600187F RID: 6271 RVA: 0x000512D6 File Offset: 0x0004F4D6
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowKeyNullException()
		{
			ThrowHelper.ThrowArgumentNullException(ExceptionArgument.key);
		}

		// Token: 0x06001880 RID: 6272 RVA: 0x000512DF File Offset: 0x0004F4DF
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowValueNullException()
		{
			throw ThrowHelper.CreateThrowValueNullException();
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x000512E6 File Offset: 0x0004F4E6
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateThrowValueNullException()
		{
			return new ArgumentException("Value is null");
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x000512F2 File Offset: 0x0004F4F2
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowOutOfMemoryException()
		{
			throw ThrowHelper.CreateOutOfMemoryException();
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x000512F9 File Offset: 0x0004F4F9
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Exception CreateOutOfMemoryException()
		{
			return new OutOfMemoryException();
		}

		// Token: 0x06001884 RID: 6276 RVA: 0x00051300 File Offset: 0x0004F500
		public static bool TryFormatThrowFormatException(out int bytesWritten)
		{
			bytesWritten = 0;
			ThrowHelper.ThrowFormatException_BadFormatSpecifier();
			return false;
		}

		// Token: 0x06001885 RID: 6277 RVA: 0x0005130B File Offset: 0x0004F50B
		public static bool TryParseThrowFormatException<[Nullable(2)] T>(out T value, out int bytesConsumed)
		{
			value = default(T);
			bytesConsumed = 0;
			ThrowHelper.ThrowFormatException_BadFormatSpecifier();
			return false;
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x0005131D File Offset: 0x0004F51D
		[NullableContext(2)]
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		public static void ThrowArgumentValidationException<T>([Nullable(new byte[] { 2, 1 })] ReadOnlySequenceSegment<T> startSegment, int startIndex, [Nullable(new byte[] { 2, 1 })] ReadOnlySequenceSegment<T> endSegment)
		{
			throw ThrowHelper.CreateArgumentValidationException<T>(startSegment, startIndex, endSegment);
		}

		// Token: 0x06001887 RID: 6279 RVA: 0x00051328 File Offset: 0x0004F528
		private static Exception CreateArgumentValidationException<[Nullable(2)] T>([Nullable(new byte[] { 2, 1 })] ReadOnlySequenceSegment<T> startSegment, int startIndex, [Nullable(new byte[] { 2, 1 })] ReadOnlySequenceSegment<T> endSegment)
		{
			if (startSegment == null)
			{
				return ThrowHelper.CreateArgumentNullException(ExceptionArgument.startSegment);
			}
			if (endSegment == null)
			{
				return ThrowHelper.CreateArgumentNullException(ExceptionArgument.endSegment);
			}
			if (startSegment != endSegment && startSegment.RunningIndex > endSegment.RunningIndex)
			{
				return ThrowHelper.CreateArgumentOutOfRangeException(ExceptionArgument.endSegment);
			}
			if (startSegment.Memory.Length < startIndex)
			{
				return ThrowHelper.CreateArgumentOutOfRangeException(ExceptionArgument.startIndex);
			}
			return ThrowHelper.CreateArgumentOutOfRangeException(ExceptionArgument.endIndex);
		}

		// Token: 0x06001888 RID: 6280 RVA: 0x00051385 File Offset: 0x0004F585
		[NullableContext(2)]
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		public static void ThrowArgumentValidationException(Array array, int start)
		{
			throw ThrowHelper.CreateArgumentValidationException(array, start);
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x0005138E File Offset: 0x0004F58E
		private static Exception CreateArgumentValidationException([Nullable(2)] Array array, int start)
		{
			if (array == null)
			{
				return ThrowHelper.CreateArgumentNullException(ExceptionArgument.array);
			}
			if (start > array.Length)
			{
				return ThrowHelper.CreateArgumentOutOfRangeException(ExceptionArgument.start);
			}
			return ThrowHelper.CreateArgumentOutOfRangeException(ExceptionArgument.length);
		}

		// Token: 0x0600188A RID: 6282 RVA: 0x000513B4 File Offset: 0x0004F5B4
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		internal static void ThrowArgumentException_TupleIncorrectType(object other)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 1);
			defaultInterpolatedStringHandler.AppendLiteral("Value tuple of incorrect type (found ");
			defaultInterpolatedStringHandler.AppendFormatted<Type>(other.GetType());
			defaultInterpolatedStringHandler.AppendLiteral(")");
			throw new ArgumentException(defaultInterpolatedStringHandler.ToStringAndClear(), "other");
		}

		// Token: 0x0600188B RID: 6283 RVA: 0x00051401 File Offset: 0x0004F601
		[<1c2fb156-e9ba-45cc-af54-d5335bdb59af>DoesNotReturn]
		public static void ThrowStartOrEndArgumentValidationException(long start)
		{
			throw ThrowHelper.CreateStartOrEndArgumentValidationException(start);
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x00051409 File Offset: 0x0004F609
		private static Exception CreateStartOrEndArgumentValidationException(long start)
		{
			if (start < 0L)
			{
				return ThrowHelper.CreateArgumentOutOfRangeException(ExceptionArgument.start);
			}
			return ThrowHelper.CreateArgumentOutOfRangeException(ExceptionArgument.length);
		}
	}
}
