using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000674 RID: 1652
	public class TargetFleets : GameEvent
	{
		// Token: 0x0600286F RID: 10351 RVA: 0x000D9876 File Offset: 0x000D7A76
		public TargetFleets(TIGameState targetingState)
		{
			this.targetingState = targetingState;
		}

		// Token: 0x04001E6D RID: 7789
		public TIGameState targetingState;
	}
}
