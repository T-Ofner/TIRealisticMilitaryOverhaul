using System;

namespace UnityEngine.Rendering
{
	// Token: 0x0200037C RID: 892
	internal static class CameraEventUtils
	{
		// Token: 0x06001D33 RID: 7475 RVA: 0x0002F6E4 File Offset: 0x0002D8E4
		public static bool IsValid(CameraEvent value)
		{
			return value >= CameraEvent.BeforeDepthTexture && value <= CameraEvent.AfterHaloAndLensFlares;
		}

		// Token: 0x04000A1E RID: 2590
		private const CameraEvent k_MinimumValue = CameraEvent.BeforeDepthTexture;

		// Token: 0x04000A1F RID: 2591
		private const CameraEvent k_MaximumValue = CameraEvent.AfterHaloAndLensFlares;
	}
}
