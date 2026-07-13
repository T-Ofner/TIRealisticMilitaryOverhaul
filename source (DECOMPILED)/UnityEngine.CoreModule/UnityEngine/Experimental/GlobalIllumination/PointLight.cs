using System;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000414 RID: 1044
	public struct PointLight
	{
		// Token: 0x04000D46 RID: 3398
		public int instanceID;

		// Token: 0x04000D47 RID: 3399
		public bool shadow;

		// Token: 0x04000D48 RID: 3400
		public LightMode mode;

		// Token: 0x04000D49 RID: 3401
		public Vector3 position;

		// Token: 0x04000D4A RID: 3402
		public Quaternion orientation;

		// Token: 0x04000D4B RID: 3403
		public LinearColor color;

		// Token: 0x04000D4C RID: 3404
		public LinearColor indirectColor;

		// Token: 0x04000D4D RID: 3405
		public float range;

		// Token: 0x04000D4E RID: 3406
		public float sphereRadius;

		// Token: 0x04000D4F RID: 3407
		public FalloffType falloff;
	}
}
