using System;
using System.Runtime.CompilerServices;

namespace System.Buffers
{
	// Token: 0x0200047B RID: 1147
	internal static class ReadOnlySequence
	{
		// Token: 0x06001931 RID: 6449 RVA: 0x000530D1 File Offset: 0x000512D1
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int SegmentToSequenceStart(int startIndex)
		{
			return startIndex | 0;
		}

		// Token: 0x06001932 RID: 6450 RVA: 0x000530D1 File Offset: 0x000512D1
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int SegmentToSequenceEnd(int endIndex)
		{
			return endIndex | 0;
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x000530D1 File Offset: 0x000512D1
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int ArrayToSequenceStart(int startIndex)
		{
			return startIndex | 0;
		}

		// Token: 0x06001934 RID: 6452 RVA: 0x000530D6 File Offset: 0x000512D6
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int ArrayToSequenceEnd(int endIndex)
		{
			return endIndex | int.MinValue;
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x000530D6 File Offset: 0x000512D6
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int MemoryManagerToSequenceStart(int startIndex)
		{
			return startIndex | int.MinValue;
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x000530D1 File Offset: 0x000512D1
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int MemoryManagerToSequenceEnd(int endIndex)
		{
			return endIndex | 0;
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x000530D6 File Offset: 0x000512D6
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int StringToSequenceStart(int startIndex)
		{
			return startIndex | int.MinValue;
		}

		// Token: 0x06001938 RID: 6456 RVA: 0x000530D6 File Offset: 0x000512D6
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int StringToSequenceEnd(int endIndex)
		{
			return endIndex | int.MinValue;
		}

		// Token: 0x04001053 RID: 4179
		public const int FlagBitMask = -2147483648;

		// Token: 0x04001054 RID: 4180
		public const int IndexBitMask = 2147483647;

		// Token: 0x04001055 RID: 4181
		public const int SegmentStartMask = 0;

		// Token: 0x04001056 RID: 4182
		public const int SegmentEndMask = 0;

		// Token: 0x04001057 RID: 4183
		public const int ArrayStartMask = 0;

		// Token: 0x04001058 RID: 4184
		public const int ArrayEndMask = -2147483648;

		// Token: 0x04001059 RID: 4185
		public const int MemoryManagerStartMask = -2147483648;

		// Token: 0x0400105A RID: 4186
		public const int MemoryManagerEndMask = 0;

		// Token: 0x0400105B RID: 4187
		public const int StringStartMask = -2147483648;

		// Token: 0x0400105C RID: 4188
		public const int StringEndMask = -2147483648;
	}
}
