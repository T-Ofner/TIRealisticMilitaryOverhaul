using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005BD RID: 1469
	public class StartFactionOperation : GameEvent
	{
		// Token: 0x060027B5 RID: 10165 RVA: 0x000D8ABC File Offset: 0x000D6CBC
		public StartFactionOperation(TIGameState actingState, IOperation operationTemplate, TIGameState target)
		{
			this.actingState = actingState;
			this.operationTemplate = operationTemplate;
			this.target = target;
		}

		// Token: 0x04001D6E RID: 7534
		public TIGameState actingState;

		// Token: 0x04001D6F RID: 7535
		public IOperation operationTemplate;

		// Token: 0x04001D70 RID: 7536
		public TIGameState target;
	}
}
