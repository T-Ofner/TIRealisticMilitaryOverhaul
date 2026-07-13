using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200066C RID: 1644
	public class CurrentTargetDetargeted : GameEvent
	{
		// Token: 0x06002867 RID: 10343 RVA: 0x000D97D4 File Offset: 0x000D79D4
		public CurrentTargetDetargeted(TIGameState oldTarget, TIGameState newTarget = null)
		{
			this.oldTarget = oldTarget;
			this.newTarget = newTarget;
		}

		// Token: 0x04001E5F RID: 7775
		public TIGameState oldTarget;

		// Token: 0x04001E60 RID: 7776
		public TIGameState newTarget;
	}
}
