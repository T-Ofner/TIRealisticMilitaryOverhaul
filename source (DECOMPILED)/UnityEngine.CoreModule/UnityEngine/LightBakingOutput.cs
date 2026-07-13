using System;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000139 RID: 313
	[NativeHeader("Runtime/Camera/SharedLightData.h")]
	public struct LightBakingOutput
	{
		// Token: 0x040003AE RID: 942
		public int probeOcclusionLightIndex;

		// Token: 0x040003AF RID: 943
		public int occlusionMaskChannel;

		// Token: 0x040003B0 RID: 944
		[NativeName("lightmapBakeMode.lightmapBakeType")]
		public LightmapBakeType lightmapBakeType;

		// Token: 0x040003B1 RID: 945
		[NativeName("lightmapBakeMode.mixedLightingMode")]
		public MixedLightingMode mixedLightingMode;

		// Token: 0x040003B2 RID: 946
		public bool isBaked;
	}
}
