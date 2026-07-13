using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace System.Buffers
{
	// Token: 0x02000485 RID: 1157
	internal static class Utilities
	{
		// Token: 0x06001967 RID: 6503 RVA: 0x00053AA9 File Offset: 0x00051CA9
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static int SelectBucketIndex(int bufferSize)
		{
			return BitOperations.Log2((uint)((bufferSize - 1) | 15)) - 3;
		}

		// Token: 0x06001968 RID: 6504 RVA: 0x00053AB8 File Offset: 0x00051CB8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static int GetMaxSizeForBucket(int binIndex)
		{
			return 16 << binIndex;
		}

		// Token: 0x06001969 RID: 6505 RVA: 0x0001908C File Offset: 0x0001728C
		internal static Utilities.MemoryPressure GetMemoryPressure()
		{
			return Utilities.MemoryPressure.Low;
		}

		// Token: 0x02000486 RID: 1158
		internal enum MemoryPressure
		{
			// Token: 0x04001078 RID: 4216
			Low,
			// Token: 0x04001079 RID: 4217
			Medium,
			// Token: 0x0400107A RID: 4218
			High
		}
	}
}
