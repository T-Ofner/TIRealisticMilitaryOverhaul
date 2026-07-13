using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003A3 RID: 931
	public enum SynchronisationStageFlags
	{
		// Token: 0x04000B3D RID: 2877
		VertexProcessing = 1,
		// Token: 0x04000B3E RID: 2878
		PixelProcessing,
		// Token: 0x04000B3F RID: 2879
		ComputeProcessing = 4,
		// Token: 0x04000B40 RID: 2880
		AllGPUOperations = 7
	}
}
