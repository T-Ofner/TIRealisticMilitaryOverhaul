using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000658 RID: 1624
	public class FleetHuntingXenofaunaStatusChange : GameEvent
	{
		// Token: 0x06002852 RID: 10322 RVA: 0x000D95ED File Offset: 0x000D77ED
		public FleetHuntingXenofaunaStatusChange(TISpaceFleetState fleet)
		{
			this.fleet = fleet;
		}

		// Token: 0x04001E49 RID: 7753
		public TISpaceFleetState fleet;
	}
}
