using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000389 RID: 905
	[Flags]
	public enum RenderTargetFlags
	{
		// Token: 0x04000AA0 RID: 2720
		None = 0,
		// Token: 0x04000AA1 RID: 2721
		ReadOnlyDepth = 1,
		// Token: 0x04000AA2 RID: 2722
		ReadOnlyStencil = 2,
		// Token: 0x04000AA3 RID: 2723
		ReadOnlyDepthStencil = 3
	}
}
