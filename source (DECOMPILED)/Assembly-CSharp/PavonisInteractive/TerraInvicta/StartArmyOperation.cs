using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005BB RID: 1467
	public class StartArmyOperation : GameEvent
	{
		// Token: 0x060027B3 RID: 10163 RVA: 0x000D8A82 File Offset: 0x000D6C82
		public StartArmyOperation(TIGameState actingState, IOperation operationTemplate, TIGameState target)
		{
			this.actingState = actingState;
			this.operationTemplate = operationTemplate;
			this.target = target;
		}

		// Token: 0x04001D68 RID: 7528
		public TIGameState actingState;

		// Token: 0x04001D69 RID: 7529
		public IOperation operationTemplate;

		// Token: 0x04001D6A RID: 7530
		public TIGameState target;
	}
}
