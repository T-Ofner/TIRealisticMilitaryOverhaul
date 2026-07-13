using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005BC RID: 1468
	public class StartFleetOperation : GameEvent
	{
		// Token: 0x060027B4 RID: 10164 RVA: 0x000D8A9F File Offset: 0x000D6C9F
		public StartFleetOperation(TIGameState actingState, IOperation operationTemplate, TIGameState target)
		{
			this.actingState = actingState;
			this.operationTemplate = operationTemplate;
			this.target = target;
		}

		// Token: 0x04001D6B RID: 7531
		public TIGameState actingState;

		// Token: 0x04001D6C RID: 7532
		public IOperation operationTemplate;

		// Token: 0x04001D6D RID: 7533
		public TIGameState target;
	}
}
