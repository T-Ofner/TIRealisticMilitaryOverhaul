using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A9B RID: 2715
	public class UpdatePayMethodForConstructionQueueAction : PlayerAction
	{
		// Token: 0x06006523 RID: 25891 RVA: 0x002F1E33 File Offset: 0x002F0033
		public UpdatePayMethodForConstructionQueueAction(TIHabModuleState shipyard, bool allowPayFromEarth)
		{
			this.shipyard = shipyard;
			this.allowPayFromEarth = allowPayFromEarth;
		}

		// Token: 0x06006524 RID: 25892 RVA: 0x002F1E4C File Offset: 0x002F004C
		public override void Execute()
		{
			TIFactionState faction = this.shipyard.sector.faction;
			List<ShipConstructionQueueItem> shipyardQueue = faction.GetShipyardQueue(this.shipyard);
			this.shipyard.shipyardAllowPayFromEarth = this.allowPayFromEarth;
			for (int i = 0; i < shipyardQueue.Count; i++)
			{
				if (!shipyardQueue[i].costPaid)
				{
					TIResourcesCost tiresourcesCost = (shipyardQueue[i].isRefit ? shipyardQueue[i].shipDesign.RefitResourceCost(this.shipyard, shipyardQueue[i].refit_originalShipDesign, true, true, shipyardQueue[i].originalSpaceShipState) : shipyardQueue[i].shipDesign.spaceResourceConstructionCost(false, this.shipyard, true, false, false));
					shipyardQueue[i].UpdateResourcesCost(this.allowPayFromEarth ? TISpaceShipTemplate.MixedResourceConstructionCost(faction, this.shipyard.hab, tiresourcesCost, faction.AvailableSpaceResources(1f), false) : tiresourcesCost);
				}
			}
			if (shipyardQueue.Count > 0 && !shipyardQueue[0].costPaid && this.allowPayFromEarth)
			{
				faction.AttemptInitiateShipConstruction(this.shipyard);
			}
		}

		// Token: 0x04004758 RID: 18264
		private TIHabModuleState shipyard;

		// Token: 0x04004759 RID: 18265
		private bool allowPayFromEarth;
	}
}
