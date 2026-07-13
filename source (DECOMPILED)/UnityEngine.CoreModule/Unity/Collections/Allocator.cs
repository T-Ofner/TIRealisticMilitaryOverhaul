using System;
using UnityEngine.Scripting;

namespace Unity.Collections
{
	// Token: 0x0200007C RID: 124
	[UsedByNativeCode]
	public enum Allocator
	{
		// Token: 0x040001C5 RID: 453
		Invalid,
		// Token: 0x040001C6 RID: 454
		None,
		// Token: 0x040001C7 RID: 455
		Temp,
		// Token: 0x040001C8 RID: 456
		TempJob,
		// Token: 0x040001C9 RID: 457
		Persistent,
		// Token: 0x040001CA RID: 458
		AudioKernel
	}
}
