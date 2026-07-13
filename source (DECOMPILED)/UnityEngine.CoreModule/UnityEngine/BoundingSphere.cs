using System;

namespace UnityEngine
{
	// Token: 0x020000EA RID: 234
	public struct BoundingSphere
	{
		// Token: 0x0600053D RID: 1341 RVA: 0x0000790E File Offset: 0x00005B0E
		public BoundingSphere(Vector3 pos, float rad)
		{
			this.position = pos;
			this.radius = rad;
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0000791F File Offset: 0x00005B1F
		public BoundingSphere(Vector4 packedSphere)
		{
			this.position = new Vector3(packedSphere.x, packedSphere.y, packedSphere.z);
			this.radius = packedSphere.w;
		}

		// Token: 0x04000307 RID: 775
		public Vector3 position;

		// Token: 0x04000308 RID: 776
		public float radius;
	}
}
