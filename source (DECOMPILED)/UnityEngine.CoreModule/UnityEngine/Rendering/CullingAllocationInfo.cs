using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003BE RID: 958
	internal struct CullingAllocationInfo
	{
		// Token: 0x04000BDF RID: 3039
		public unsafe VisibleLight* visibleLightsPtr;

		// Token: 0x04000BE0 RID: 3040
		public unsafe VisibleLight* visibleOffscreenVertexLightsPtr;

		// Token: 0x04000BE1 RID: 3041
		public unsafe VisibleReflectionProbe* visibleReflectionProbesPtr;

		// Token: 0x04000BE2 RID: 3042
		public int visibleLightCount;

		// Token: 0x04000BE3 RID: 3043
		public int visibleOffscreenVertexLightCount;

		// Token: 0x04000BE4 RID: 3044
		public int visibleReflectionProbeCount;
	}
}
