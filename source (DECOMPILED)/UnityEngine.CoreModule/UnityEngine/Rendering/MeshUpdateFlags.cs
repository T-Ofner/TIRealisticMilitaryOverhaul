using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000368 RID: 872
	[Flags]
	public enum MeshUpdateFlags
	{
		// Token: 0x04000966 RID: 2406
		Default = 0,
		// Token: 0x04000967 RID: 2407
		DontValidateIndices = 1,
		// Token: 0x04000968 RID: 2408
		DontResetBoneBounds = 2,
		// Token: 0x04000969 RID: 2409
		DontNotifyMeshUsers = 4,
		// Token: 0x0400096A RID: 2410
		DontRecalculateBounds = 8
	}
}
