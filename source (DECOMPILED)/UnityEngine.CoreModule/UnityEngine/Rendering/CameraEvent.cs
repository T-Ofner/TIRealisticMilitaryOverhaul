using System;

namespace UnityEngine.Rendering
{
	// Token: 0x0200037B RID: 891
	public enum CameraEvent
	{
		// Token: 0x04000A05 RID: 2565
		BeforeDepthTexture,
		// Token: 0x04000A06 RID: 2566
		AfterDepthTexture,
		// Token: 0x04000A07 RID: 2567
		BeforeDepthNormalsTexture,
		// Token: 0x04000A08 RID: 2568
		AfterDepthNormalsTexture,
		// Token: 0x04000A09 RID: 2569
		BeforeGBuffer,
		// Token: 0x04000A0A RID: 2570
		AfterGBuffer,
		// Token: 0x04000A0B RID: 2571
		BeforeLighting,
		// Token: 0x04000A0C RID: 2572
		AfterLighting,
		// Token: 0x04000A0D RID: 2573
		BeforeFinalPass,
		// Token: 0x04000A0E RID: 2574
		AfterFinalPass,
		// Token: 0x04000A0F RID: 2575
		BeforeForwardOpaque,
		// Token: 0x04000A10 RID: 2576
		AfterForwardOpaque,
		// Token: 0x04000A11 RID: 2577
		BeforeImageEffectsOpaque,
		// Token: 0x04000A12 RID: 2578
		AfterImageEffectsOpaque,
		// Token: 0x04000A13 RID: 2579
		BeforeSkybox,
		// Token: 0x04000A14 RID: 2580
		AfterSkybox,
		// Token: 0x04000A15 RID: 2581
		BeforeForwardAlpha,
		// Token: 0x04000A16 RID: 2582
		AfterForwardAlpha,
		// Token: 0x04000A17 RID: 2583
		BeforeImageEffects,
		// Token: 0x04000A18 RID: 2584
		AfterImageEffects,
		// Token: 0x04000A19 RID: 2585
		AfterEverything,
		// Token: 0x04000A1A RID: 2586
		BeforeReflections,
		// Token: 0x04000A1B RID: 2587
		AfterReflections,
		// Token: 0x04000A1C RID: 2588
		BeforeHaloAndLensFlares,
		// Token: 0x04000A1D RID: 2589
		AfterHaloAndLensFlares
	}
}
