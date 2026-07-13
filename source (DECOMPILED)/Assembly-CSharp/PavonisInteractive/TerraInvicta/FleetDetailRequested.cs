using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005CD RID: 1485
	public class FleetDetailRequested : GameEvent
	{
		// Token: 0x060027C5 RID: 10181 RVA: 0x000D8BBA File Offset: 0x000D6DBA
		public FleetDetailRequested(TISpaceFleetState fleet)
		{
			this.fleet = fleet;
		}

		// Token: 0x04001D80 RID: 7552
		public TISpaceFleetState fleet;
	}
}
