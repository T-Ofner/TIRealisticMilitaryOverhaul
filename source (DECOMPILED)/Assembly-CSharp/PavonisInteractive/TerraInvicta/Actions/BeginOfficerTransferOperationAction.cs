using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A47 RID: 2631
	internal class BeginOfficerTransferOperationAction : PlayerAction
	{
		// Token: 0x0600646F RID: 25711 RVA: 0x002EEF0F File Offset: 0x002ED10F
		public BeginOfficerTransferOperationAction(TISpaceFleetState fleet, Dictionary<TIOfficerState, OfficerCarrierState> plan)
		{
			this.fleetID = fleet.ID;
			this.plan = plan;
		}

		// Token: 0x06006470 RID: 25712 RVA: 0x002EEF2C File Offset: 0x002ED12C
		public override void Execute()
		{
			TISpaceFleetState state = this.fleetID.GetState<TISpaceFleetState>(false);
			state.SetOfficerTransferPlan(this.plan);
			state.faction.playerControl.StartAction(new ConfirmOperationAction(state, state, new TransferOfficersOperation(), TransferOfficersOperation.ResourceCostOptions(this.plan).FirstOrDefault<TIResourcesCost>(), null));
		}

		// Token: 0x04004670 RID: 18032
		private GameStateID fleetID;

		// Token: 0x04004671 RID: 18033
		private Dictionary<TIOfficerState, OfficerCarrierState> plan;
	}
}
