using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A5D RID: 2653
	public class ConfirmOperationAction : PlayerAction
	{
		// Token: 0x0600649C RID: 25756 RVA: 0x002EF9DB File Offset: 0x002EDBDB
		public ConfirmOperationAction(TIGameState actorState, TIGameState target, IOperation operation, TIResourcesCost resourcesCost = null, Trajectory trajectory = null)
		{
			this.actorID = actorState.ID;
			this.targetID = target.ID;
			this.operation = operation;
			this.resourcesCost = resourcesCost;
			this.trajectory = trajectory;
		}

		// Token: 0x0600649D RID: 25757 RVA: 0x002EFA14 File Offset: 0x002EDC14
		public override void Execute()
		{
			TIGameState state = this.actorID.GetState<TIGameState>(true);
			TIGameState state2 = this.targetID.GetState<TIGameState>(true);
			IOperation operation = this.operation;
			if (operation == null)
			{
				return;
			}
			operation.OnOperationConfirm(state, state2, this.resourcesCost, this.trajectory);
		}

		// Token: 0x040046A3 RID: 18083
		private GameStateID actorID;

		// Token: 0x040046A4 RID: 18084
		private GameStateID targetID;

		// Token: 0x040046A5 RID: 18085
		private IOperation operation;

		// Token: 0x040046A6 RID: 18086
		private TIResourcesCost resourcesCost;

		// Token: 0x040046A7 RID: 18087
		private Trajectory trajectory;
	}
}
