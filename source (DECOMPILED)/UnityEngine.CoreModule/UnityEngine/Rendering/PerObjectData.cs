using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003C6 RID: 966
	[Flags]
	public enum PerObjectData
	{
		// Token: 0x04000C04 RID: 3076
		None = 0,
		// Token: 0x04000C05 RID: 3077
		LightProbe = 1,
		// Token: 0x04000C06 RID: 3078
		ReflectionProbes = 2,
		// Token: 0x04000C07 RID: 3079
		LightProbeProxyVolume = 4,
		// Token: 0x04000C08 RID: 3080
		Lightmaps = 8,
		// Token: 0x04000C09 RID: 3081
		LightData = 16,
		// Token: 0x04000C0A RID: 3082
		MotionVectors = 32,
		// Token: 0x04000C0B RID: 3083
		LightIndices = 64,
		// Token: 0x04000C0C RID: 3084
		ReflectionProbeData = 128,
		// Token: 0x04000C0D RID: 3085
		OcclusionProbe = 256,
		// Token: 0x04000C0E RID: 3086
		OcclusionProbeProxyVolume = 512,
		// Token: 0x04000C0F RID: 3087
		ShadowMask = 1024
	}
}
