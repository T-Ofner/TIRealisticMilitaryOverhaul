using System;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Systems
{
	// Token: 0x02000986 RID: 2438
	[Serializable]
	public struct SpaceObject : IComponentData
	{
		// Token: 0x040041A7 RID: 16807
		public SpaceObjectType ObjectType;

		// Token: 0x040041A8 RID: 16808
		public Vector3d Position;

		// Token: 0x040041A9 RID: 16809
		public double Mass;

		// Token: 0x040041AA RID: 16810
		public double MeanRadius;

		// Token: 0x040041AB RID: 16811
		public Quaterniond SpatialRotation;

		// Token: 0x040041AC RID: 16812
		public double ModelScale;

		// Token: 0x040041AD RID: 16813
		public double MapScale;

		// Token: 0x040041AE RID: 16814
		public DateTime Epoch;

		// Token: 0x040041AF RID: 16815
		public double SOI;
	}
}
