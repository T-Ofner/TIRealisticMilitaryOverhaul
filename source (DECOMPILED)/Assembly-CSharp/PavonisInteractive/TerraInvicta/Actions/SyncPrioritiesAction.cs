using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A95 RID: 2709
	public class SyncPrioritiesAction : PlayerAction
	{
		// Token: 0x06006515 RID: 25877 RVA: 0x002F1C13 File Offset: 0x002EFE13
		public SyncPrioritiesAction(TIControlPoint sourceControlPoint)
		{
			this.controlPointID = sourceControlPoint.ID;
		}

		// Token: 0x06006516 RID: 25878 RVA: 0x002F1C28 File Offset: 0x002EFE28
		public override void Execute()
		{
			TIControlPoint state = this.controlPointID.GetState<TIControlPoint>(false);
			state.nation.SyncAllPriorites(state.positionInNation);
		}

		// Token: 0x0400474A RID: 18250
		private GameStateID controlPointID;
	}
}
