using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200064C RID: 1612
	public class FleetDisbanded : GameEvent
	{
		// Token: 0x06002846 RID: 10310 RVA: 0x000D9524 File Offset: 0x000D7724
		public FleetDisbanded(TISpaceFleetState fleet)
		{
			this.fleet = fleet;
		}

		// Token: 0x04001E3A RID: 7738
		public TISpaceFleetState fleet;
	}
}
