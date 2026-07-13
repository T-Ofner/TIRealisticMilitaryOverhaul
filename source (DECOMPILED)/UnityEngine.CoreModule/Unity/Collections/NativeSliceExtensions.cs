using System;

namespace Unity.Collections
{
	// Token: 0x02000087 RID: 135
	public static class NativeSliceExtensions
	{
		// Token: 0x0600024F RID: 591 RVA: 0x00004AD0 File Offset: 0x00002CD0
		public static NativeSlice<T> Slice<T>(this NativeArray<T> thisArray) where T : struct
		{
			return new NativeSlice<T>(thisArray);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00004AE8 File Offset: 0x00002CE8
		public static NativeSlice<T> Slice<T>(this NativeArray<T> thisArray, int start) where T : struct
		{
			return new NativeSlice<T>(thisArray, start);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00004B04 File Offset: 0x00002D04
		public static NativeSlice<T> Slice<T>(this NativeArray<T> thisArray, int start, int length) where T : struct
		{
			return new NativeSlice<T>(thisArray, start, length);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00004B20 File Offset: 0x00002D20
		public static NativeSlice<T> Slice<T>(this NativeSlice<T> thisSlice) where T : struct
		{
			return thisSlice;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00004B34 File Offset: 0x00002D34
		public static NativeSlice<T> Slice<T>(this NativeSlice<T> thisSlice, int start) where T : struct
		{
			return new NativeSlice<T>(thisSlice, start);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00004B50 File Offset: 0x00002D50
		public static NativeSlice<T> Slice<T>(this NativeSlice<T> thisSlice, int start, int length) where T : struct
		{
			return new NativeSlice<T>(thisSlice, start, length);
		}
	}
}
