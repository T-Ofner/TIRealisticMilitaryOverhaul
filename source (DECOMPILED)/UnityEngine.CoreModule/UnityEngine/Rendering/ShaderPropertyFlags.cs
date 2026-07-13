using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003E8 RID: 1000
	[Flags]
	public enum ShaderPropertyFlags
	{
		// Token: 0x04000CC3 RID: 3267
		None = 0,
		// Token: 0x04000CC4 RID: 3268
		HideInInspector = 1,
		// Token: 0x04000CC5 RID: 3269
		PerRendererData = 2,
		// Token: 0x04000CC6 RID: 3270
		NoScaleOffset = 4,
		// Token: 0x04000CC7 RID: 3271
		Normal = 8,
		// Token: 0x04000CC8 RID: 3272
		HDR = 16,
		// Token: 0x04000CC9 RID: 3273
		Gamma = 32,
		// Token: 0x04000CCA RID: 3274
		NonModifiableTextureData = 64,
		// Token: 0x04000CCB RID: 3275
		MainTexture = 128,
		// Token: 0x04000CCC RID: 3276
		MainColor = 256
	}
}
