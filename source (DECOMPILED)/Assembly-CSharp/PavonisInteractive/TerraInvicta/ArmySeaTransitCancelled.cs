using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000618 RID: 1560
	public class ArmySeaTransitCancelled : GameEvent
	{
		// Token: 0x06002810 RID: 10256 RVA: 0x000D90E7 File Offset: 0x000D72E7
		public ArmySeaTransitCancelled(TIArmyState army)
		{
			this.army = army;
		}

		// Token: 0x04001DE2 RID: 7650
		public TIArmyState army;
	}
}
