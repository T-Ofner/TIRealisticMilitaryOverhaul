using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005D8 RID: 1496
	public class ForceFleetOperation : GameEvent
	{
		// Token: 0x060027D0 RID: 10192 RVA: 0x000D8C83 File Offset: 0x000D6E83
		public ForceFleetOperation(TISpaceFleetState fleet, TIGameState target, TIOperationTemplate operation)
		{
			this.fleet = fleet;
			this.target = target;
			this.operation = operation;
		}

		// Token: 0x04001D90 RID: 7568
		public TISpaceFleetState fleet;

		// Token: 0x04001D91 RID: 7569
		public TIGameState target;

		// Token: 0x04001D92 RID: 7570
		public TIOperationTemplate operation;
	}
}
