using System;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering
{
	// Token: 0x020003A0 RID: 928
	[MovedFrom("UnityEngine.Experimental.Rendering")]
	public enum RenderingThreadingMode
	{
		// Token: 0x04000B2A RID: 2858
		Direct,
		// Token: 0x04000B2B RID: 2859
		SingleThreaded,
		// Token: 0x04000B2C RID: 2860
		MultiThreaded,
		// Token: 0x04000B2D RID: 2861
		LegacyJobified,
		// Token: 0x04000B2E RID: 2862
		NativeGraphicsJobs,
		// Token: 0x04000B2F RID: 2863
		NativeGraphicsJobsWithoutRenderThread
	}
}
