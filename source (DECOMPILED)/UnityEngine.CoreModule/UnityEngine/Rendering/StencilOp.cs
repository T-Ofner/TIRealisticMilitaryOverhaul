using System;
using UnityEngine.Bindings;

namespace UnityEngine.Rendering
{
	// Token: 0x02000377 RID: 887
	[NativeHeader("Runtime/GfxDevice/GfxDeviceTypes.h")]
	public enum StencilOp
	{
		// Token: 0x040009F0 RID: 2544
		Keep,
		// Token: 0x040009F1 RID: 2545
		Zero,
		// Token: 0x040009F2 RID: 2546
		Replace,
		// Token: 0x040009F3 RID: 2547
		IncrementSaturate,
		// Token: 0x040009F4 RID: 2548
		DecrementSaturate,
		// Token: 0x040009F5 RID: 2549
		Invert,
		// Token: 0x040009F6 RID: 2550
		IncrementWrap,
		// Token: 0x040009F7 RID: 2551
		DecrementWrap
	}
}
