using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000602 RID: 1538
	public class RegionDataUpdated : GameEvent
	{
		// Token: 0x060027FA RID: 10234 RVA: 0x000D8F47 File Offset: 0x000D7147
		public RegionDataUpdated(TIRegionState region)
		{
			this.region = region;
			GameControl.eventManager.TriggerEvent(new NationDataUpdated(region.nation), null, new object[] { region.nation });
		}

		// Token: 0x04001DC5 RID: 7621
		public TIRegionState region;
	}
}
