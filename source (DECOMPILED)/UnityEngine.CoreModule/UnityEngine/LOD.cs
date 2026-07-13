using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200017B RID: 379
	[UsedByNativeCode]
	public struct LOD
	{
		// Token: 0x06000D89 RID: 3465 RVA: 0x00011431 File Offset: 0x0000F631
		public LOD(float screenRelativeTransitionHeight, Renderer[] renderers)
		{
			this.screenRelativeTransitionHeight = screenRelativeTransitionHeight;
			this.fadeTransitionWidth = 0f;
			this.renderers = renderers;
		}

		// Token: 0x0400051C RID: 1308
		public float screenRelativeTransitionHeight;

		// Token: 0x0400051D RID: 1309
		public float fadeTransitionWidth;

		// Token: 0x0400051E RID: 1310
		public Renderer[] renderers;
	}
}
