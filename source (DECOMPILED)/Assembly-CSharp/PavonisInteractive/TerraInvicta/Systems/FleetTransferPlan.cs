using System;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Systems
{
	// Token: 0x0200098B RID: 2443
	[Serializable]
	public struct FleetTransferPlan : IComponentData
	{
		// Token: 0x040041BC RID: 16828
		public TISpaceFleetState fleet;

		// Token: 0x040041BD RID: 16829
		public Vector3d StartPoint;

		// Token: 0x040041BE RID: 16830
		public Vector3d EndPoint;

		// Token: 0x040041BF RID: 16831
		public double TotalSeconds;

		// Token: 0x040041C0 RID: 16832
		public DateTime StartTime;

		// Token: 0x040041C1 RID: 16833
		public DateTime EndTime;

		// Token: 0x040041C2 RID: 16834
		public List<Orbit> TransferSegments;

		// Token: 0x040041C3 RID: 16835
		public TINaturalSpaceObjectState commonBarycenter;

		// Token: 0x040041C4 RID: 16836
		public bool planningOnly;
	}
}
