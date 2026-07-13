using System;

namespace Unity.Profiling.LowLevel
{
	// Token: 0x02000043 RID: 67
	public enum ProfilerMarkerDataType : byte
	{
		// Token: 0x0400010D RID: 269
		Int32 = 2,
		// Token: 0x0400010E RID: 270
		UInt32,
		// Token: 0x0400010F RID: 271
		Int64,
		// Token: 0x04000110 RID: 272
		UInt64,
		// Token: 0x04000111 RID: 273
		Float,
		// Token: 0x04000112 RID: 274
		Double,
		// Token: 0x04000113 RID: 275
		String16 = 9,
		// Token: 0x04000114 RID: 276
		Blob8 = 11
	}
}
