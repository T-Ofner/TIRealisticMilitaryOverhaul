using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005E3 RID: 1507
	public class RegionEntityUpdated : GameEvent
	{
		// Token: 0x060027DB RID: 10203 RVA: 0x000D8D1A File Offset: 0x000D6F1A
		public RegionEntityUpdated(TIRegionEntityState facility)
		{
			this.facility = facility;
		}

		// Token: 0x04001D99 RID: 7577
		public TIRegionEntityState facility;
	}
}
