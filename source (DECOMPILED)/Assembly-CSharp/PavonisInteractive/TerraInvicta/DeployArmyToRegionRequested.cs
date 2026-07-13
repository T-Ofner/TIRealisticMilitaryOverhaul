using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000683 RID: 1667
	public class DeployArmyToRegionRequested : GameEvent
	{
		// Token: 0x0600287E RID: 10366 RVA: 0x000D9926 File Offset: 0x000D7B26
		public DeployArmyToRegionRequested(TIArmyState army, TIRegionState region, bool deployAll)
		{
			this.army = army;
			this.region = region;
			this.deployAll = deployAll;
		}

		// Token: 0x04001E75 RID: 7797
		public TIArmyState army;

		// Token: 0x04001E76 RID: 7798
		public TIRegionState region;

		// Token: 0x04001E77 RID: 7799
		public bool deployAll;
	}
}
