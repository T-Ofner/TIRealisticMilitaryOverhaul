using System;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000417 RID: 1047
	public struct DiscLight
	{
		// Token: 0x04000D68 RID: 3432
		public int instanceID;

		// Token: 0x04000D69 RID: 3433
		public bool shadow;

		// Token: 0x04000D6A RID: 3434
		public LightMode mode;

		// Token: 0x04000D6B RID: 3435
		public Vector3 position;

		// Token: 0x04000D6C RID: 3436
		public Quaternion orientation;

		// Token: 0x04000D6D RID: 3437
		public LinearColor color;

		// Token: 0x04000D6E RID: 3438
		public LinearColor indirectColor;

		// Token: 0x04000D6F RID: 3439
		public float range;

		// Token: 0x04000D70 RID: 3440
		public float radius;

		// Token: 0x04000D71 RID: 3441
		public FalloffType falloff;
	}
}
