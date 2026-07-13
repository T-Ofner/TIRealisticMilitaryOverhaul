using System;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000416 RID: 1046
	public struct RectangleLight
	{
		// Token: 0x04000D5D RID: 3421
		public int instanceID;

		// Token: 0x04000D5E RID: 3422
		public bool shadow;

		// Token: 0x04000D5F RID: 3423
		public LightMode mode;

		// Token: 0x04000D60 RID: 3424
		public Vector3 position;

		// Token: 0x04000D61 RID: 3425
		public Quaternion orientation;

		// Token: 0x04000D62 RID: 3426
		public LinearColor color;

		// Token: 0x04000D63 RID: 3427
		public LinearColor indirectColor;

		// Token: 0x04000D64 RID: 3428
		public float range;

		// Token: 0x04000D65 RID: 3429
		public float width;

		// Token: 0x04000D66 RID: 3430
		public float height;

		// Token: 0x04000D67 RID: 3431
		public FalloffType falloff;
	}
}
