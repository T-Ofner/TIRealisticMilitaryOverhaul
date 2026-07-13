using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000AA0 RID: 2720
	public class NationAI_ArmyOperation : SimulationAction
	{
		// Token: 0x0600652F RID: 25903 RVA: 0x002F2112 File Offset: 0x002F0312
		public NationAI_ArmyOperation(TIArmyState army, TIGameState target, IOperation operation)
		{
			this.actorID = army.ID;
			this.targetID = target.ID;
			this.operation = operation;
		}

		// Token: 0x06006530 RID: 25904 RVA: 0x002F213C File Offset: 0x002F033C
		public override void Execute()
		{
			TIArmyState state = this.actorID.GetState<TIArmyState>(false);
			TIGameState state2 = this.targetID.GetState<TIGameState>(true);
			this.operation.OnOperationConfirm(state, state2, null, null);
		}

		// Token: 0x04004761 RID: 18273
		private GameStateID actorID;

		// Token: 0x04004762 RID: 18274
		private GameStateID targetID;

		// Token: 0x04004763 RID: 18275
		private IOperation operation;
	}
}
