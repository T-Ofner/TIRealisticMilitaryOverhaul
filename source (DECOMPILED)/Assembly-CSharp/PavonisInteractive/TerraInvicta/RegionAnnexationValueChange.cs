using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000611 RID: 1553
	public class RegionAnnexationValueChange : GameEvent
	{
		// Token: 0x06002809 RID: 10249 RVA: 0x000D905B File Offset: 0x000D725B
		public RegionAnnexationValueChange(TIRegionState region, TIArmyState annexingArmy)
		{
			this.region = region;
			this.army = annexingArmy;
		}

		// Token: 0x04001DD6 RID: 7638
		public TIRegionState region;

		// Token: 0x04001DD7 RID: 7639
		public TIArmyState army;
	}
}
