using System;
using UnityEngine.Bindings;

namespace Unity.IO.LowLevel.Unsafe
{
	// Token: 0x0200006E RID: 110
	[NativeHeader("Runtime/File/AsyncReadManagerMetrics.h")]
	public enum ProcessingState
	{
		// Token: 0x0400018D RID: 397
		Unknown,
		// Token: 0x0400018E RID: 398
		InQueue,
		// Token: 0x0400018F RID: 399
		Reading,
		// Token: 0x04000190 RID: 400
		Completed,
		// Token: 0x04000191 RID: 401
		Failed,
		// Token: 0x04000192 RID: 402
		Canceled
	}
}
