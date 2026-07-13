using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200067A RID: 1658
	public class TargetHabs : GameEvent
	{
		// Token: 0x06002875 RID: 10357 RVA: 0x000D98D0 File Offset: 0x000D7AD0
		public TargetHabs(TIGameState targetingState)
		{
			this.targetingState = targetingState;
		}

		// Token: 0x04001E73 RID: 7795
		public TIGameState targetingState;
	}
}
