using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A9C RID: 2716
	public class UpdatePayMethodForTopofConstructionQueueAction : PlayerAction
	{
		// Token: 0x06006525 RID: 25893 RVA: 0x002F1F6E File Offset: 0x002F016E
		public UpdatePayMethodForTopofConstructionQueueAction(TIHabModuleState shipyard, TIFactionGoalState goal)
		{
			this.shipyard = shipyard;
			this.goal = goal;
		}

		// Token: 0x06006526 RID: 25894 RVA: 0x002F1F84 File Offset: 0x002F0184
		public override void Execute()
		{
			TIFactionState faction = this.shipyard.sector.faction;
			List<ShipConstructionQueueItem> shipyardQueue = faction.GetShipyardQueue(this.shipyard);
			if (shipyardQueue.Count > 0 && !shipyardQueue[0].costPaid)
			{
				TIResourcesCost tiresourcesCost = (shipyardQueue[0].isRefit ? shipyardQueue[0].shipDesign.RefitResourceCost(this.shipyard, shipyardQueue[0].refit_originalShipDesign, true, true, shipyardQueue[0].originalSpaceShipState) : shipyardQueue[0].shipDesign.spaceResourceConstructionCost(false, this.shipyard, true, false, false));
				shipyardQueue[0].UpdateResourcesCost(TISpaceShipTemplate.MixedResourceConstructionCost(faction, this.shipyard.hab, tiresourcesCost, faction.AvailableSpaceResources(faction.player.isAI ? AIEvaluators.SpaceResourcesForShipBuild(this.goal) : 1f), false));
				faction.AttemptInitiateShipConstruction(this.shipyard);
			}
		}

		// Token: 0x0400475A RID: 18266
		private TIHabModuleState shipyard;

		// Token: 0x0400475B RID: 18267
		private TIFactionGoalState goal;
	}
}
