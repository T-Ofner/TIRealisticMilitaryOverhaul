using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000670 RID: 1648
	public class OperationTargettedEvent : GameEvent
	{
		// Token: 0x0600286B RID: 10347 RVA: 0x000D982C File Offset: 0x000D7A2C
		public OperationTargettedEvent(TIGameState target, TIGameState actorState)
		{
			this.target = target;
			this.actorState = actorState;
		}

		// Token: 0x04001E67 RID: 7783
		public TIGameState target;

		// Token: 0x04001E68 RID: 7784
		public TIGameState actorState;
	}
}
