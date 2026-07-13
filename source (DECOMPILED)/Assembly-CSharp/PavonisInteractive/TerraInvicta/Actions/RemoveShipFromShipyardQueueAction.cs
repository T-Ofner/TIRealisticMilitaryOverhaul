using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A72 RID: 2674
	public class RemoveShipFromShipyardQueueAction : PlayerAction
	{
		// Token: 0x060064CC RID: 25804 RVA: 0x002F08CD File Offset: 0x002EEACD
		public RemoveShipFromShipyardQueueAction(TIHabModuleState shipyard, ShipConstructionQueueItem item)
		{
			this.shipyard = shipyard;
			this.item = item;
		}

		// Token: 0x060064CD RID: 25805 RVA: 0x002F08E4 File Offset: 0x002EEAE4
		public override void Execute()
		{
			if (this.item.isRefit)
			{
				this.shipyard.ref_faction.CompleteShipConstruction(this.shipyard, true, this.item);
			}
			this.shipyard.sector.faction.RemoveShipFromShipyardQueue(this.shipyard, this.item);
		}

		// Token: 0x040046DC RID: 18140
		private TIHabModuleState shipyard;

		// Token: 0x040046DD RID: 18141
		private ShipConstructionQueueItem item;
	}
}
