using System;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000415 RID: 1045
	public struct SpotLight
	{
		// Token: 0x04000D50 RID: 3408
		public int instanceID;

		// Token: 0x04000D51 RID: 3409
		public bool shadow;

		// Token: 0x04000D52 RID: 3410
		public LightMode mode;

		// Token: 0x04000D53 RID: 3411
		public Vector3 position;

		// Token: 0x04000D54 RID: 3412
		public Quaternion orientation;

		// Token: 0x04000D55 RID: 3413
		public LinearColor color;

		// Token: 0x04000D56 RID: 3414
		public LinearColor indirectColor;

		// Token: 0x04000D57 RID: 3415
		public float range;

		// Token: 0x04000D58 RID: 3416
		public float sphereRadius;

		// Token: 0x04000D59 RID: 3417
		public float coneAngle;

		// Token: 0x04000D5A RID: 3418
		public float innerConeAngle;

		// Token: 0x04000D5B RID: 3419
		public FalloffType falloff;

		// Token: 0x04000D5C RID: 3420
		public AngularFalloffType angularFalloff;
	}
}
