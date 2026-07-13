using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A43 RID: 2627
	public class ApproachDockAction : PlayerAction
	{
		// Token: 0x06006467 RID: 25703 RVA: 0x002EEB18 File Offset: 0x002ECD18
		public ApproachDockAction(TIHabState hab, TISpaceFleetState fleet)
		{
			this.habID = hab.ID;
			this.fleetID = fleet.ID;
		}

		// Token: 0x06006468 RID: 25704 RVA: 0x002EEB38 File Offset: 0x002ECD38
		public override void Execute()
		{
			TIHabState state = this.habID.GetState<TIHabState>(false);
			this.fleetID.GetState<TISpaceFleetState>(false).ApproachDock(state);
		}

		// Token: 0x04004666 RID: 18022
		private GameStateID habID;

		// Token: 0x04004667 RID: 18023
		private GameStateID fleetID;
	}
}
