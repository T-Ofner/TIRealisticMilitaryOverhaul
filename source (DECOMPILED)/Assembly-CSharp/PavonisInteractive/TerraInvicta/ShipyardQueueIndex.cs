using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007A4 RID: 1956
	[Obsolete]
	public struct ShipyardQueueIndex
	{
		// Token: 0x06004173 RID: 16755 RVA: 0x001A6B28 File Offset: 0x001A4D28
		public ShipyardQueueIndex(TISectorState sector, int slot)
		{
			this.sector = sector;
			this.slot = slot;
			sector.faction.nShipyardQueues.Add(this.habModule, new List<ShipConstructionQueueItem>());
		}

		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x06004174 RID: 16756 RVA: 0x001A6B53 File Offset: 0x001A4D53
		public TIHabModuleState habModule
		{
			get
			{
				return this.sector.habModules[this.slot];
			}
		}

		// Token: 0x04002731 RID: 10033
		public TISectorState sector;

		// Token: 0x04002732 RID: 10034
		public int slot;
	}
}
