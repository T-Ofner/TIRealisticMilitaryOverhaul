using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006A3 RID: 1699
	public class FleetFormationSelected : GameEvent
	{
		// Token: 0x060028A2 RID: 10402 RVA: 0x000D9B81 File Offset: 0x000D7D81
		public FleetFormationSelected(TISpaceFleetState fleet)
		{
			this.fleet = fleet;
		}

		// Token: 0x04001E9F RID: 7839
		public TISpaceFleetState fleet;
	}
}
