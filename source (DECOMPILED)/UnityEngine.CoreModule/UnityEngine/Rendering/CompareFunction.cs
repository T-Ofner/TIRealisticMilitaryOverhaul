using System;
using UnityEngine.Bindings;

namespace UnityEngine.Rendering
{
	// Token: 0x02000374 RID: 884
	[NativeHeader("Runtime/GfxDevice/GfxDeviceTypes.h")]
	public enum CompareFunction
	{
		// Token: 0x040009DC RID: 2524
		Disabled,
		// Token: 0x040009DD RID: 2525
		Never,
		// Token: 0x040009DE RID: 2526
		Less,
		// Token: 0x040009DF RID: 2527
		Equal,
		// Token: 0x040009E0 RID: 2528
		LessEqual,
		// Token: 0x040009E1 RID: 2529
		Greater,
		// Token: 0x040009E2 RID: 2530
		NotEqual,
		// Token: 0x040009E3 RID: 2531
		GreaterEqual,
		// Token: 0x040009E4 RID: 2532
		Always
	}
}
