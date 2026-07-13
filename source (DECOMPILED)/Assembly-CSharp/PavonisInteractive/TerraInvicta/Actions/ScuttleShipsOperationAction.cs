using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A7B RID: 2683
	public class ScuttleShipsOperationAction : PlayerAction
	{
		// Token: 0x060064DE RID: 25822 RVA: 0x002F0CC8 File Offset: 0x002EEEC8
		public ScuttleShipsOperationAction(TISpaceFleetState fleet, List<TISpaceShipState> shipsToDestroy)
		{
			this.fleet = fleet.ID;
			foreach (TISpaceShipState tispaceShipState in shipsToDestroy)
			{
				this.shipsToDestroyIDs.Add(tispaceShipState.ID);
			}
		}

		// Token: 0x060064DF RID: 25823 RVA: 0x002F0D40 File Offset: 0x002EEF40
		public override void Execute()
		{
			TISpaceFleetState state = this.fleet.GetState<TISpaceFleetState>(false);
			List<TISpaceShipState> newShipList = new List<TISpaceShipState>();
			this.shipsToDestroyIDs.ForEach(delegate(GameStateID x)
			{
				newShipList.Add(x.GetState<TISpaceShipState>(false));
			});
			ScuttleShipsOperation.ScuttleShipsFromFleet(state, newShipList);
		}

		// Token: 0x040046F4 RID: 18164
		private GameStateID fleet;

		// Token: 0x040046F5 RID: 18165
		private List<GameStateID> shipsToDestroyIDs = new List<GameStateID>();
	}
}
