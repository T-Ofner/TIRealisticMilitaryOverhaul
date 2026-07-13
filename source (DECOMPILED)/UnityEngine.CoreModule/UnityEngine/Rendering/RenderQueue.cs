using System;

namespace UnityEngine.Rendering
{
	// Token: 0x0200036E RID: 878
	public enum RenderQueue
	{
		// Token: 0x04000997 RID: 2455
		Background = 1000,
		// Token: 0x04000998 RID: 2456
		Geometry = 2000,
		// Token: 0x04000999 RID: 2457
		AlphaTest = 2450,
		// Token: 0x0400099A RID: 2458
		GeometryLast = 2500,
		// Token: 0x0400099B RID: 2459
		Transparent = 3000,
		// Token: 0x0400099C RID: 2460
		Overlay = 4000
	}
}
