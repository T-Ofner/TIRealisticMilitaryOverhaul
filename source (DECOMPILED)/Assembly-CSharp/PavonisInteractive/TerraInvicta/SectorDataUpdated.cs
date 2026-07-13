using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000642 RID: 1602
	public class SectorDataUpdated : GameEvent
	{
		// Token: 0x0600283A RID: 10298 RVA: 0x000D946D File Offset: 0x000D766D
		public SectorDataUpdated(TISectorState sector)
		{
			this.sector = sector;
		}

		// Token: 0x04001E2F RID: 7727
		public TISectorState sector;
	}
}
