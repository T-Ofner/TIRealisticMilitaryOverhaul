using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A53 RID: 2643
	public class RetractRadiatorsAction : PlayerAction
	{
		// Token: 0x06006487 RID: 25735 RVA: 0x002EF4E0 File Offset: 0x002ED6E0
		public RetractRadiatorsAction(TISpaceShipState ship)
		{
			this.shipID = ship.ID;
		}

		// Token: 0x06006488 RID: 25736 RVA: 0x002EF4F4 File Offset: 0x002ED6F4
		public override void Execute()
		{
			TISpaceShipState state = this.shipID.GetState<TISpaceShipState>(false);
			if (state.radiatorsExtended && !state.radiatorsExtending && !state.radiatorsRetracting)
			{
				state.InitiateRetractRadiators();
			}
		}

		// Token: 0x04004691 RID: 18065
		private GameStateID shipID;
	}
}
