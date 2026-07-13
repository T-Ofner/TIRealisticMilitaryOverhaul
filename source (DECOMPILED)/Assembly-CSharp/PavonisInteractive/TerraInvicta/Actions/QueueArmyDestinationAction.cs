using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A70 RID: 2672
	internal class QueueArmyDestinationAction : PlayerAction
	{
		// Token: 0x060064C8 RID: 25800 RVA: 0x002F0829 File Offset: 0x002EEA29
		public QueueArmyDestinationAction(TIArmyState army, TIRegionState destination)
		{
			this.armyID = army.ID;
			this.destinationID = destination.ID;
		}

		// Token: 0x060064C9 RID: 25801 RVA: 0x002F084C File Offset: 0x002EEA4C
		public override void Execute()
		{
			TIArmyState state = this.armyID.GetState<TIArmyState>(true);
			TIRegionState state2 = this.destinationID.GetState<TIRegionState>(true);
			state.destinationQueue.Add(state2);
		}

		// Token: 0x040046D8 RID: 18136
		private GameStateID armyID;

		// Token: 0x040046D9 RID: 18137
		private GameStateID destinationID;
	}
}
