using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200060A RID: 1546
	public class AlienLandingDamaged : GameEvent
	{
		// Token: 0x06002802 RID: 10242 RVA: 0x000D8FEB File Offset: 0x000D71EB
		public AlienLandingDamaged(TIRegionUFOLandingState landing)
		{
			this.landing = landing;
		}

		// Token: 0x04001DCE RID: 7630
		public TIRegionUFOLandingState landing;
	}
}
