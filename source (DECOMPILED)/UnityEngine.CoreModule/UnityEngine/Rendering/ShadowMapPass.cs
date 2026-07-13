using System;

namespace UnityEngine.Rendering
{
	// Token: 0x0200037E RID: 894
	[Flags]
	public enum ShadowMapPass
	{
		// Token: 0x04000A28 RID: 2600
		PointlightPositiveX = 1,
		// Token: 0x04000A29 RID: 2601
		PointlightNegativeX = 2,
		// Token: 0x04000A2A RID: 2602
		PointlightPositiveY = 4,
		// Token: 0x04000A2B RID: 2603
		PointlightNegativeY = 8,
		// Token: 0x04000A2C RID: 2604
		PointlightPositiveZ = 16,
		// Token: 0x04000A2D RID: 2605
		PointlightNegativeZ = 32,
		// Token: 0x04000A2E RID: 2606
		DirectionalCascade0 = 64,
		// Token: 0x04000A2F RID: 2607
		DirectionalCascade1 = 128,
		// Token: 0x04000A30 RID: 2608
		DirectionalCascade2 = 256,
		// Token: 0x04000A31 RID: 2609
		DirectionalCascade3 = 512,
		// Token: 0x04000A32 RID: 2610
		Spotlight = 1024,
		// Token: 0x04000A33 RID: 2611
		Pointlight = 63,
		// Token: 0x04000A34 RID: 2612
		Directional = 960,
		// Token: 0x04000A35 RID: 2613
		All = 2047
	}
}
