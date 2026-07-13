using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000637 RID: 1591
	public class BeginBombardment : GameEvent
	{
		// Token: 0x0600282F RID: 10287 RVA: 0x000D939E File Offset: 0x000D759E
		public BeginBombardment(TISpaceFleetState fleet, TIGameState target, TISpaceBodyState spaceBody)
		{
			this.fleet = fleet;
			this.target = target;
			this.spaceBody = spaceBody;
		}

		// Token: 0x04001E1E RID: 7710
		public TISpaceFleetState fleet;

		// Token: 0x04001E1F RID: 7711
		public TIGameState target;

		// Token: 0x04001E20 RID: 7712
		public TISpaceBodyState spaceBody;
	}
}
