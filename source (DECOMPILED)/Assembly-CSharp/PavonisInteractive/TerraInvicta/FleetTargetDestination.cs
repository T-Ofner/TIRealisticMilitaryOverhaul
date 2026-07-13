using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000698 RID: 1688
	public class FleetTargetDestination : GameEvent
	{
		// Token: 0x06002893 RID: 10387 RVA: 0x000D9AA1 File Offset: 0x000D7CA1
		public FleetTargetDestination(TISpaceFleetState fleet)
		{
			this.fleet = fleet;
		}

		// Token: 0x04001E93 RID: 7827
		public TISpaceFleetState fleet;
	}
}
