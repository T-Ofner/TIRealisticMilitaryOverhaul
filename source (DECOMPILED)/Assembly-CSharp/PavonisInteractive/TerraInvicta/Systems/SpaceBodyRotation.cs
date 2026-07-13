using System;
using Unity.Entities;

namespace PavonisInteractive.TerraInvicta.Systems
{
	// Token: 0x02000988 RID: 2440
	[Serializable]
	public struct SpaceBodyRotation : IComponentData
	{
		// Token: 0x040041B2 RID: 16818
		public double RotationPeriod_s;

		// Token: 0x040041B3 RID: 16819
		public double RotationOffset_rad;
	}
}
