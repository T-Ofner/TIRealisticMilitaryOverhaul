using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A52 RID: 2642
	public class ExtendRadiatorsAction : PlayerAction
	{
		// Token: 0x06006485 RID: 25733 RVA: 0x002EF493 File Offset: 0x002ED693
		public ExtendRadiatorsAction(TISpaceShipState ship)
		{
			this.shipID = ship.ID;
		}

		// Token: 0x06006486 RID: 25734 RVA: 0x002EF4A8 File Offset: 0x002ED6A8
		public override void Execute()
		{
			TISpaceShipState state = this.shipID.GetState<TISpaceShipState>(false);
			if (!state.radiatorsExtended && !state.radiatorsExtending && !state.radiatorsRetracting)
			{
				state.InitiateExtendRadiators();
			}
		}

		// Token: 0x04004690 RID: 18064
		private GameStateID shipID;
	}
}
