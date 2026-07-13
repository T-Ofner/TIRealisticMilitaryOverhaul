using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003B9 RID: 953
	[Flags]
	public enum CullingOptions
	{
		// Token: 0x04000BB9 RID: 3001
		None = 0,
		// Token: 0x04000BBA RID: 3002
		ForceEvenIfCameraIsNotActive = 1,
		// Token: 0x04000BBB RID: 3003
		OcclusionCull = 2,
		// Token: 0x04000BBC RID: 3004
		NeedsLighting = 4,
		// Token: 0x04000BBD RID: 3005
		NeedsReflectionProbes = 8,
		// Token: 0x04000BBE RID: 3006
		Stereo = 16,
		// Token: 0x04000BBF RID: 3007
		DisablePerObjectCulling = 32,
		// Token: 0x04000BC0 RID: 3008
		ShadowCasters = 64
	}
}
