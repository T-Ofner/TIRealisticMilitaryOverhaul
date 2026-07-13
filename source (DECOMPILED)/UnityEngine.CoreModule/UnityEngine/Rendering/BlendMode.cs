using System;
using UnityEngine.Bindings;

namespace UnityEngine.Rendering
{
	// Token: 0x02000372 RID: 882
	[NativeHeader("Runtime/GfxDevice/GfxDeviceTypes.h")]
	public enum BlendMode
	{
		// Token: 0x040009AB RID: 2475
		Zero,
		// Token: 0x040009AC RID: 2476
		One,
		// Token: 0x040009AD RID: 2477
		DstColor,
		// Token: 0x040009AE RID: 2478
		SrcColor,
		// Token: 0x040009AF RID: 2479
		OneMinusDstColor,
		// Token: 0x040009B0 RID: 2480
		SrcAlpha,
		// Token: 0x040009B1 RID: 2481
		OneMinusSrcColor,
		// Token: 0x040009B2 RID: 2482
		DstAlpha,
		// Token: 0x040009B3 RID: 2483
		OneMinusDstAlpha,
		// Token: 0x040009B4 RID: 2484
		SrcAlphaSaturate,
		// Token: 0x040009B5 RID: 2485
		OneMinusSrcAlpha
	}
}
