using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000629 RID: 1577
	public class FleetOperationWithDurationComplete : GameEvent
	{
		// Token: 0x06002821 RID: 10273 RVA: 0x000D921E File Offset: 0x000D741E
		public FleetOperationWithDurationComplete(TISpaceFleetState fleet)
		{
			this.fleet = fleet;
		}

		// Token: 0x04001DFB RID: 7675
		public TISpaceFleetState fleet;
	}
}
