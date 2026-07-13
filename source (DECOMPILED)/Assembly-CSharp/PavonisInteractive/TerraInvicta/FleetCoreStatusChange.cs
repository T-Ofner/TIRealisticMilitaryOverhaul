using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000627 RID: 1575
	public class FleetCoreStatusChange : GameEvent
	{
		// Token: 0x0600281F RID: 10271 RVA: 0x000D9200 File Offset: 0x000D7400
		public FleetCoreStatusChange(TISpaceFleetState fleet)
		{
			this.fleet = fleet;
		}

		// Token: 0x04001DF9 RID: 7673
		public TISpaceFleetState fleet;
	}
}
