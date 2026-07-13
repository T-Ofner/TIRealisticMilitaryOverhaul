using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000617 RID: 1559
	public class ArmySeaTransits : GameEvent
	{
		// Token: 0x0600280F RID: 10255 RVA: 0x000D90D1 File Offset: 0x000D72D1
		public ArmySeaTransits(TIArmyState army, TIRegionState destinationRegion)
		{
			this.army = army;
			this.destinationRegion = destinationRegion;
		}

		// Token: 0x04001DE0 RID: 7648
		public TIArmyState army;

		// Token: 0x04001DE1 RID: 7649
		public TIRegionState destinationRegion;
	}
}
