using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005BE RID: 1470
	public class OperationExecuted : GameEvent
	{
		// Token: 0x060027B6 RID: 10166 RVA: 0x000D8AD9 File Offset: 0x000D6CD9
		public OperationExecuted(TIGameState actingState, IOperation operationTemplate, TIGameState target)
		{
			this.actingState = actingState;
			this.operationTemplate = operationTemplate;
			this.target = target;
		}

		// Token: 0x04001D71 RID: 7537
		public TIGameState actingState;

		// Token: 0x04001D72 RID: 7538
		public IOperation operationTemplate;

		// Token: 0x04001D73 RID: 7539
		public TIGameState target;
	}
}
