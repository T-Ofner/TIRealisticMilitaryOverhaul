using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x02000383 RID: 899
	[UsedByNativeCode]
	public enum GraphicsDeviceType
	{
		// Token: 0x04000A69 RID: 2665
		[Obsolete("OpenGL2 is no longer supported in Unity 5.5+")]
		OpenGL2,
		// Token: 0x04000A6A RID: 2666
		[Obsolete("Direct3D 9 is no longer supported in Unity 2017.2+")]
		Direct3D9,
		// Token: 0x04000A6B RID: 2667
		Direct3D11,
		// Token: 0x04000A6C RID: 2668
		[Obsolete("PS3 is no longer supported in Unity 5.5+")]
		PlayStation3,
		// Token: 0x04000A6D RID: 2669
		Null,
		// Token: 0x04000A6E RID: 2670
		[Obsolete("Xbox360 is no longer supported in Unity 5.5+")]
		Xbox360 = 6,
		// Token: 0x04000A6F RID: 2671
		OpenGLES2 = 8,
		// Token: 0x04000A70 RID: 2672
		OpenGLES3 = 11,
		// Token: 0x04000A71 RID: 2673
		[Obsolete("PVita is no longer supported as of Unity 2018")]
		PlayStationVita,
		// Token: 0x04000A72 RID: 2674
		PlayStation4,
		// Token: 0x04000A73 RID: 2675
		XboxOne,
		// Token: 0x04000A74 RID: 2676
		[Obsolete("PlayStationMobile is no longer supported in Unity 5.3+")]
		PlayStationMobile,
		// Token: 0x04000A75 RID: 2677
		Metal,
		// Token: 0x04000A76 RID: 2678
		OpenGLCore,
		// Token: 0x04000A77 RID: 2679
		Direct3D12,
		// Token: 0x04000A78 RID: 2680
		[Obsolete("Nintendo 3DS support is unavailable since 2018.1")]
		N3DS,
		// Token: 0x04000A79 RID: 2681
		Vulkan = 21,
		// Token: 0x04000A7A RID: 2682
		Switch,
		// Token: 0x04000A7B RID: 2683
		XboxOneD3D12,
		// Token: 0x04000A7C RID: 2684
		GameCoreXboxOne,
		// Token: 0x04000A7D RID: 2685
		[Obsolete("GameCoreScarlett is deprecated, please use GameCoreXboxSeries (UnityUpgradable) -> GameCoreXboxSeries", false)]
		GameCoreScarlett = -1,
		// Token: 0x04000A7E RID: 2686
		GameCoreXboxSeries = 25,
		// Token: 0x04000A7F RID: 2687
		PlayStation5,
		// Token: 0x04000A80 RID: 2688
		PlayStation5NGGC
	}
}
