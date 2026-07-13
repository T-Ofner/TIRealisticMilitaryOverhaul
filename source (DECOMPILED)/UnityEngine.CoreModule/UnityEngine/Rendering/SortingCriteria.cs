using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003D7 RID: 983
	[Flags]
	public enum SortingCriteria
	{
		// Token: 0x04000C54 RID: 3156
		None = 0,
		// Token: 0x04000C55 RID: 3157
		SortingLayer = 1,
		// Token: 0x04000C56 RID: 3158
		RenderQueue = 2,
		// Token: 0x04000C57 RID: 3159
		BackToFront = 4,
		// Token: 0x04000C58 RID: 3160
		QuantizedFrontToBack = 8,
		// Token: 0x04000C59 RID: 3161
		OptimizeStateChanges = 16,
		// Token: 0x04000C5A RID: 3162
		CanvasOrder = 32,
		// Token: 0x04000C5B RID: 3163
		RendererPriority = 64,
		// Token: 0x04000C5C RID: 3164
		CommonOpaque = 59,
		// Token: 0x04000C5D RID: 3165
		CommonTransparent = 23
	}
}
