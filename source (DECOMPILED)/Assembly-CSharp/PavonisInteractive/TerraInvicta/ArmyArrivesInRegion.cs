using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000619 RID: 1561
	public class ArmyArrivesInRegion : GameEvent
	{
		// Token: 0x06002811 RID: 10257 RVA: 0x000D90F6 File Offset: 0x000D72F6
		public ArmyArrivesInRegion(TIArmyState army, TIRegionState region)
		{
			this.army = army;
			this.region = region;
		}

		// Token: 0x04001DE3 RID: 7651
		public TIArmyState army;

		// Token: 0x04001DE4 RID: 7652
		public TIRegionState region;
	}
}
