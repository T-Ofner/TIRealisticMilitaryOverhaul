using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005E6 RID: 1510
	public class ShipConstructionUpdated : GameEvent
	{
		// Token: 0x060027DE RID: 10206 RVA: 0x000D8D47 File Offset: 0x000D6F47
		public ShipConstructionUpdated(TIFactionState faction, TIHabModuleState shipyard, ShipConstructionQueueItem queueItem)
		{
			this.faction = faction;
			this.shipyard = shipyard;
			this.queueItem = queueItem;
		}

		// Token: 0x04001D9C RID: 7580
		public TIFactionState faction;

		// Token: 0x04001D9D RID: 7581
		public TIHabModuleState shipyard;

		// Token: 0x04001D9E RID: 7582
		public ShipConstructionQueueItem queueItem;
	}
}
