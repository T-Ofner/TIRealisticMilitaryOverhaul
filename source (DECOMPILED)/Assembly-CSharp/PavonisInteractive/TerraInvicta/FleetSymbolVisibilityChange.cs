using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200062C RID: 1580
	public class FleetSymbolVisibilityChange : GameEvent
	{
		// Token: 0x06002824 RID: 10276 RVA: 0x000D9260 File Offset: 0x000D7460
		public FleetSymbolVisibilityChange(TISpaceFleetState fleet, bool active)
		{
			this.fleet = fleet;
			this.active = active;
		}

		// Token: 0x04001E01 RID: 7681
		public TISpaceFleetState fleet;

		// Token: 0x04001E02 RID: 7682
		public bool active;
	}
}
