using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000612 RID: 1554
	public class RegionAnnexationCancelled : GameEvent
	{
		// Token: 0x0600280A RID: 10250 RVA: 0x000D9071 File Offset: 0x000D7271
		public RegionAnnexationCancelled(TIRegionState region, TIArmyState annexingArmy)
		{
			this.region = region;
			this.army = annexingArmy;
		}

		// Token: 0x04001DD8 RID: 7640
		public TIRegionState region;

		// Token: 0x04001DD9 RID: 7641
		public TIArmyState army;
	}
}
