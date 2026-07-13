using System;

namespace UnityEngine
{
	// Token: 0x02000163 RID: 355
	[Flags]
	public enum RenderTextureCreationFlags
	{
		// Token: 0x040004CC RID: 1228
		MipMap = 1,
		// Token: 0x040004CD RID: 1229
		AutoGenerateMips = 2,
		// Token: 0x040004CE RID: 1230
		SRGB = 4,
		// Token: 0x040004CF RID: 1231
		EyeTexture = 8,
		// Token: 0x040004D0 RID: 1232
		EnableRandomWrite = 16,
		// Token: 0x040004D1 RID: 1233
		CreatedFromScript = 32,
		// Token: 0x040004D2 RID: 1234
		AllowVerticalFlip = 128,
		// Token: 0x040004D3 RID: 1235
		NoResolvedColorSurface = 256,
		// Token: 0x040004D4 RID: 1236
		DynamicallyScalable = 1024,
		// Token: 0x040004D5 RID: 1237
		BindMS = 2048
	}
}
