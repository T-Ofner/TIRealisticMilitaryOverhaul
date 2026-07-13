using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000380 RID: 896
	public enum PassType
	{
		// Token: 0x04000A4F RID: 2639
		Normal,
		// Token: 0x04000A50 RID: 2640
		Vertex,
		// Token: 0x04000A51 RID: 2641
		VertexLM,
		// Token: 0x04000A52 RID: 2642
		[Obsolete("VertexLMRGBM PassType is obsolete. Please use VertexLM PassType together with DecodeLightmap shader function.")]
		VertexLMRGBM,
		// Token: 0x04000A53 RID: 2643
		ForwardBase,
		// Token: 0x04000A54 RID: 2644
		ForwardAdd,
		// Token: 0x04000A55 RID: 2645
		LightPrePassBase,
		// Token: 0x04000A56 RID: 2646
		LightPrePassFinal,
		// Token: 0x04000A57 RID: 2647
		ShadowCaster,
		// Token: 0x04000A58 RID: 2648
		Deferred = 10,
		// Token: 0x04000A59 RID: 2649
		Meta,
		// Token: 0x04000A5A RID: 2650
		MotionVectors,
		// Token: 0x04000A5B RID: 2651
		ScriptableRenderPipeline,
		// Token: 0x04000A5C RID: 2652
		ScriptableRenderPipelineDefaultUnlit
	}
}
