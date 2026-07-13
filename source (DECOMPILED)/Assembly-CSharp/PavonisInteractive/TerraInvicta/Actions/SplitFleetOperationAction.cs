using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A93 RID: 2707
	public class SplitFleetOperationAction : PlayerAction
	{
		// Token: 0x170010F8 RID: 4344
		// (get) Token: 0x0600650F RID: 25871 RVA: 0x002F1A73 File Offset: 0x002EFC73
		// (set) Token: 0x06006510 RID: 25872 RVA: 0x002F1A7B File Offset: 0x002EFC7B
		public TISpaceFleetState newFleet { get; private set; }

		// Token: 0x06006511 RID: 25873 RVA: 0x002F1A84 File Offset: 0x002EFC84
		public SplitFleetOperationAction(TISpaceFleetState oldFleet, List<TISpaceShipState> newFleetShips, FactionGoal_Fleet goal = null)
		{
			this.oldFleetID = oldFleet.ID;
			foreach (TISpaceShipState tispaceShipState in newFleetShips)
			{
				this.newFleetShipIDs.Add(tispaceShipState.ID);
			}
			this.goal = goal;
		}

		// Token: 0x06006512 RID: 25874 RVA: 0x002F1B00 File Offset: 0x002EFD00
		public override void Execute()
		{
			TISpaceFleetState state = this.oldFleetID.GetState<TISpaceFleetState>(false);
			List<TISpaceShipState> newShipList = new List<TISpaceShipState>();
			this.newFleetShipIDs.ForEach(delegate(GameStateID x)
			{
				newShipList.Add(x.GetState<TISpaceShipState>(false));
			});
			this.newFleet = SplitFleetOperation.BuildFleetFromSelectedTargets(state, newShipList, this.goal);
			state.unreachableLocations.Clear();
		}

		// Token: 0x04004744 RID: 18244
		private GameStateID oldFleetID;

		// Token: 0x04004745 RID: 18245
		private List<GameStateID> newFleetShipIDs = new List<GameStateID>();

		// Token: 0x04004746 RID: 18246
		private FactionGoal_Fleet goal;
	}
}
