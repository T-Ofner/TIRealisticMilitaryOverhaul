using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003CE RID: 974
	[Flags]
	public enum RenderStateMask
	{
		// Token: 0x04000C33 RID: 3123
		Nothing = 0,
		// Token: 0x04000C34 RID: 3124
		Blend = 1,
		// Token: 0x04000C35 RID: 3125
		Raster = 2,
		// Token: 0x04000C36 RID: 3126
		Depth = 4,
		// Token: 0x04000C37 RID: 3127
		Stencil = 8,
		// Token: 0x04000C38 RID: 3128
		Everything = 15
	}
}
