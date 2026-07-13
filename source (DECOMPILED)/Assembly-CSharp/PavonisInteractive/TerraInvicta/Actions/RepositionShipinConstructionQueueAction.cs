using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A74 RID: 2676
	public class RepositionShipinConstructionQueueAction : PlayerAction
	{
		// Token: 0x060064D0 RID: 25808 RVA: 0x002F097A File Offset: 0x002EEB7A
		public RepositionShipinConstructionQueueAction(TIHabModuleState shipyard, ShipConstructionQueueItem item, int newIndex)
		{
			this.shipyard = shipyard;
			this.item = item;
			this.newIndex = newIndex;
		}

		// Token: 0x060064D1 RID: 25809 RVA: 0x002F0997 File Offset: 0x002EEB97
		public override void Execute()
		{
			this.shipyard.sector.faction.RepositionShipinShipyardQueue(this.shipyard, this.item, this.newIndex);
		}

		// Token: 0x040046E0 RID: 18144
		private TIHabModuleState shipyard;

		// Token: 0x040046E1 RID: 18145
		private ShipConstructionQueueItem item;

		// Token: 0x040046E2 RID: 18146
		private int newIndex;
	}
}
