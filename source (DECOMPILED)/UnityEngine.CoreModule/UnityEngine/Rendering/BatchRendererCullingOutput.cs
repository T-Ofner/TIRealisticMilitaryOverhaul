using System;
using Unity.Jobs;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020003AF RID: 943
	[UsedByNativeCode]
	[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
	internal struct BatchRendererCullingOutput
	{
		// Token: 0x04000B71 RID: 2929
		public JobHandle cullingJobsFence;

		// Token: 0x04000B72 RID: 2930
		public Matrix4x4 cullingMatrix;

		// Token: 0x04000B73 RID: 2931
		public unsafe Plane* cullingPlanes;

		// Token: 0x04000B74 RID: 2932
		public unsafe BatchVisibility* batchVisibility;

		// Token: 0x04000B75 RID: 2933
		public unsafe int* visibleIndices;

		// Token: 0x04000B76 RID: 2934
		public unsafe int* visibleIndicesY;

		// Token: 0x04000B77 RID: 2935
		public int cullingPlanesCount;

		// Token: 0x04000B78 RID: 2936
		public int batchVisibilityCount;

		// Token: 0x04000B79 RID: 2937
		public int visibleIndicesCount;

		// Token: 0x04000B7A RID: 2938
		public float nearPlane;
	}
}
