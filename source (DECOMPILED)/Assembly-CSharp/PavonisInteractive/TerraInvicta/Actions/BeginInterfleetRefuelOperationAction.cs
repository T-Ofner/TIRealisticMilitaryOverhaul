using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A46 RID: 2630
	internal class BeginInterfleetRefuelOperationAction : PlayerAction
	{
		// Token: 0x0600646D RID: 25709 RVA: 0x002EEE97 File Offset: 0x002ED097
		public BeginInterfleetRefuelOperationAction(TISpaceFleetState fleet, List<PropellantSharingEvent> plan)
		{
			this.fleetID = fleet.ID;
			this.plan = plan;
		}

		// Token: 0x0600646E RID: 25710 RVA: 0x002EEEB4 File Offset: 0x002ED0B4
		public override void Execute()
		{
			TISpaceFleetState state = this.fleetID.GetState<TISpaceFleetState>(false);
			state.SetPropellantSharingPlan(this.plan);
			TIResourcesCost tiresourcesCost = new TIResourcesCost();
			tiresourcesCost.SetCompletionTime_Days(InterfleetRefuelOperation.GetRefuelDuration_days(this.plan));
			state.faction.playerControl.StartAction(new ConfirmOperationAction(state, state, new InterfleetRefuelOperation(), tiresourcesCost, null));
		}

		// Token: 0x0400466E RID: 18030
		private GameStateID fleetID;

		// Token: 0x0400466F RID: 18031
		private List<PropellantSharingEvent> plan;
	}
}
