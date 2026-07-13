using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200065E RID: 1630
	public class SectorSelectedEvent : GameEvent
	{
		// Token: 0x06002858 RID: 10328 RVA: 0x000D9647 File Offset: 0x000D7847
		public SectorSelectedEvent(TISectorState sector)
		{
			this.sector = sector;
		}

		// Token: 0x04001E4F RID: 7759
		public TISectorState sector;
	}
}
