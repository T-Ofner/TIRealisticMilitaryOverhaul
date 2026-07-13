using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A4F RID: 2639
	internal class ClearArmyDestinationQueueAction : PlayerAction
	{
		// Token: 0x0600647F RID: 25727 RVA: 0x002EF3FF File Offset: 0x002ED5FF
		public ClearArmyDestinationQueueAction(TIArmyState army)
		{
			this.armyID = army.ID;
		}

		// Token: 0x06006480 RID: 25728 RVA: 0x002EF413 File Offset: 0x002ED613
		public override void Execute()
		{
			this.armyID.GetState<TIArmyState>(true).destinationQueue.Clear();
		}

		// Token: 0x0400468B RID: 18059
		private GameStateID armyID;
	}
}
