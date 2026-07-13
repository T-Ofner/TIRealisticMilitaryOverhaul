using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000641 RID: 1601
	public class SectorAssignedToFaction : GameEvent
	{
		// Token: 0x06002839 RID: 10297 RVA: 0x000D945E File Offset: 0x000D765E
		public SectorAssignedToFaction(TISectorState sector)
		{
			this.sector = sector;
		}

		// Token: 0x04001E2E RID: 7726
		public TISectorState sector;
	}
}
