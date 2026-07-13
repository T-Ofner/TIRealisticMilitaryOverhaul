using System;
using PavonisInteractive.TerraInvicta.Systems;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Components
{
	// Token: 0x020009C1 RID: 2497
	public class MapComponent : MonoBehaviour
	{
		// Token: 0x040042CB RID: 17099
		public TISpaceBodyState State;

		// Token: 0x040042CC RID: 17100
		public MapController MapController;

		// Token: 0x040042CD RID: 17101
		public SpaceObjectController SpaceObjectController;

		// Token: 0x040042CE RID: 17102
		public SpaceObjectLODComponent LodComponentLink;

		// Token: 0x040042CF RID: 17103
		public SpaceObject SpaceObjectLink;
	}
}
