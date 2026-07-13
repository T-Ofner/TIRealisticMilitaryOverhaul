using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000609 RID: 1545
	public class AlienFacilityDamaged : GameEvent
	{
		// Token: 0x06002801 RID: 10241 RVA: 0x000D8FDC File Offset: 0x000D71DC
		public AlienFacilityDamaged(TIRegionAlienFacilityState facility)
		{
			this.facility = facility;
		}

		// Token: 0x04001DCD RID: 7629
		public TIRegionAlienFacilityState facility;
	}
}
