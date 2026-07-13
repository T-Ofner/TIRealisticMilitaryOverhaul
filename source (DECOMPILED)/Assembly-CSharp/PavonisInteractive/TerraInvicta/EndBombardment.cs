using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000638 RID: 1592
	public class EndBombardment : GameEvent
	{
		// Token: 0x06002830 RID: 10288 RVA: 0x000D93BB File Offset: 0x000D75BB
		public EndBombardment(TISpaceFleetState fleet, TIGameState target, TISpaceBodyState spaceBody)
		{
			this.fleet = fleet;
			this.target = target;
			this.spaceBody = spaceBody;
		}

		// Token: 0x04001E21 RID: 7713
		public TISpaceFleetState fleet;

		// Token: 0x04001E22 RID: 7714
		public TIGameState target;

		// Token: 0x04001E23 RID: 7715
		public TISpaceBodyState spaceBody;
	}
}
