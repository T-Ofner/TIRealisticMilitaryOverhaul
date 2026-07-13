using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000677 RID: 1655
	public class TargetHabSites : GameEvent
	{
		// Token: 0x06002872 RID: 10354 RVA: 0x000D989C File Offset: 0x000D7A9C
		public TargetHabSites(TIGameState targetingState, TISpaceBodyState spaceBody = null)
		{
			this.targetingState = targetingState;
			this.spaceBody = spaceBody;
		}

		// Token: 0x04001E6F RID: 7791
		public TIGameState targetingState;

		// Token: 0x04001E70 RID: 7792
		public TISpaceBodyState spaceBody;
	}
}
