using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000614 RID: 1556
	public class ArmyAssignedToFaction : GameEvent
	{
		// Token: 0x0600280C RID: 10252 RVA: 0x000D9096 File Offset: 0x000D7296
		public ArmyAssignedToFaction(TIArmyState army, TIFactionState faction)
		{
			this.army = army;
			this.faction = faction;
		}

		// Token: 0x04001DDB RID: 7643
		public TIArmyState army;

		// Token: 0x04001DDC RID: 7644
		public TIFactionState faction;
	}
}
