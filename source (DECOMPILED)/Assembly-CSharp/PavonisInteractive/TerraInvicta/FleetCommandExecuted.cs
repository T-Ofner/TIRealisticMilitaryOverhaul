using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006D3 RID: 1747
	public class FleetCommandExecuted : GameEvent
	{
		// Token: 0x060028D2 RID: 10450 RVA: 0x000D9F59 File Offset: 0x000D8159
		public FleetCommandExecuted(List<TISpaceShipState> ships, TIFleetCommandTemplate fleetCommand)
		{
			this.ships = ships;
			this.fleetCommand = fleetCommand;
		}

		// Token: 0x04001EF4 RID: 7924
		public List<TISpaceShipState> ships;

		// Token: 0x04001EF5 RID: 7925
		public TIFleetCommandTemplate fleetCommand;
	}
}
