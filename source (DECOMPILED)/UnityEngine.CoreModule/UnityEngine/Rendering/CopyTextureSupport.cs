using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000399 RID: 921
	[Flags]
	public enum CopyTextureSupport
	{
		// Token: 0x04000B0A RID: 2826
		None = 0,
		// Token: 0x04000B0B RID: 2827
		Basic = 1,
		// Token: 0x04000B0C RID: 2828
		Copy3D = 2,
		// Token: 0x04000B0D RID: 2829
		DifferentTypes = 4,
		// Token: 0x04000B0E RID: 2830
		TextureToRT = 8,
		// Token: 0x04000B0F RID: 2831
		RTToTexture = 16
	}
}
