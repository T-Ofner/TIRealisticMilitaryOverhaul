using System;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000115 RID: 277
	[NativeType("Runtime/GfxDevice/GfxDeviceTypes.h")]
	public enum ComputeBufferMode
	{
		// Token: 0x04000365 RID: 869
		Immutable,
		// Token: 0x04000366 RID: 870
		Dynamic,
		// Token: 0x04000367 RID: 871
		Circular,
		// Token: 0x04000368 RID: 872
		StreamOut,
		// Token: 0x04000369 RID: 873
		SubUpdates
	}
}
