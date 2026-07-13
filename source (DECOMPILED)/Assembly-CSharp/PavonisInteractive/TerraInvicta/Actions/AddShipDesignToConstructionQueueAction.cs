using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A40 RID: 2624
	public class AddShipDesignToConstructionQueueAction : PlayerAction
	{
		// Token: 0x06006460 RID: 25696 RVA: 0x002EE938 File Offset: 0x002ECB38
		public AddShipDesignToConstructionQueueAction(TIHabModuleState shipyard, TISpaceShipTemplate ship, bool allowPayFromEarth, float resourceFraction, FactionGoal_Fleet goal, bool isRefit = false, TISpaceShipTemplate originalShipDesign = null, TISpaceShipState originalShipState = null)
		{
			this.shipyard = shipyard;
			this.ship = ship;
			this.allowPayFromEarth = allowPayFromEarth;
			this.resourceFraction = resourceFraction;
			this.goal = goal;
			this.isRefit = isRefit;
			this.originalShipDesign = originalShipDesign;
			this.originalShipState = originalShipState;
		}

		// Token: 0x06006461 RID: 25697 RVA: 0x002EE988 File Offset: 0x002ECB88
		public override void Execute()
		{
			this.shipyard.sector.faction.AddShipToShipyardQueue(this.shipyard, this.ship, this.allowPayFromEarth, this.resourceFraction, this.goal, this.isRefit, this.originalShipDesign, this.originalShipState);
			if (this.isRefit)
			{
				this.originalShipState.councilorPassengers.ForEach(delegate(TICouncilorState x)
				{
					x.SetLocation(this.shipyard.hab);
				});
				this.originalShipState.fleet.RemoveShipsFromFleet(new List<TISpaceShipState> { this.originalShipState }, null);
			}
			this.shipyard.sector.faction.CompleteMilestone(CampaignMilestone.TutorialBuildShip);
		}

		// Token: 0x04004658 RID: 18008
		private TIHabModuleState shipyard;

		// Token: 0x04004659 RID: 18009
		private TISpaceShipTemplate ship;

		// Token: 0x0400465A RID: 18010
		private bool allowPayFromEarth;

		// Token: 0x0400465B RID: 18011
		private float resourceFraction;

		// Token: 0x0400465C RID: 18012
		private FactionGoal_Fleet goal;

		// Token: 0x0400465D RID: 18013
		private bool isRefit;

		// Token: 0x0400465E RID: 18014
		public TISpaceShipTemplate originalShipDesign;

		// Token: 0x0400465F RID: 18015
		public TISpaceShipState originalShipState;
	}
}
