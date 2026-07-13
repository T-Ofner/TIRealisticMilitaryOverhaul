using System;
using Unity.Entities;

namespace PavonisInteractive.TerraInvicta.Systems
{
	// Token: 0x02000987 RID: 2439
	[Serializable]
	public struct LagrangePoint : IComponentData
	{
		// Token: 0x040041B0 RID: 16816
		public Entity RelatedSpaceBody;

		// Token: 0x040041B1 RID: 16817
		public int Point;
	}
}
