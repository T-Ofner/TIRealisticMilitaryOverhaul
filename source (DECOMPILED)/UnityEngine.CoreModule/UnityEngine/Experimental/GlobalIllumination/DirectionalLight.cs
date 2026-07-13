using System;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000413 RID: 1043
	public struct DirectionalLight
	{
		// Token: 0x04000D3D RID: 3389
		public int instanceID;

		// Token: 0x04000D3E RID: 3390
		public bool shadow;

		// Token: 0x04000D3F RID: 3391
		public LightMode mode;

		// Token: 0x04000D40 RID: 3392
		public Vector3 position;

		// Token: 0x04000D41 RID: 3393
		public Quaternion orientation;

		// Token: 0x04000D42 RID: 3394
		public LinearColor color;

		// Token: 0x04000D43 RID: 3395
		public LinearColor indirectColor;

		// Token: 0x04000D44 RID: 3396
		public float penumbraWidthRadian;

		// Token: 0x04000D45 RID: 3397
		[Obsolete("Directional lights support cookies now. In order to position the cookie projection in the world, a position and full orientation are necessary. Use the position and orientation members instead of the direction parameter.", true)]
		public Vector3 direction;
	}
}
