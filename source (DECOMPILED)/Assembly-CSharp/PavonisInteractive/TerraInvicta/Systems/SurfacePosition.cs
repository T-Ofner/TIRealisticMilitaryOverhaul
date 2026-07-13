using System;
using Unity.Entities;

namespace PavonisInteractive.TerraInvicta.Systems
{
	// Token: 0x02000989 RID: 2441
	[Serializable]
	public struct SurfacePosition : IComponentData
	{
		// Token: 0x040041B4 RID: 16820
		public double Lat;

		// Token: 0x040041B5 RID: 16821
		public double Lng;
	}
}
