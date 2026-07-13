using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200015A RID: 346
	[UsedByNativeCode]
	[NativeHeader("Runtime/Graphics/ColorGamut.h")]
	public enum ColorGamut
	{
		// Token: 0x0400043F RID: 1087
		sRGB,
		// Token: 0x04000440 RID: 1088
		Rec709,
		// Token: 0x04000441 RID: 1089
		Rec2020,
		// Token: 0x04000442 RID: 1090
		DisplayP3,
		// Token: 0x04000443 RID: 1091
		HDR10,
		// Token: 0x04000444 RID: 1092
		DolbyHDR
	}
}
