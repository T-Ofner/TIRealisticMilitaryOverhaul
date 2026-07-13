using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000613 RID: 1555
	public class MajorRegionStatusChange : GameEvent
	{
		// Token: 0x0600280B RID: 10251 RVA: 0x000D9087 File Offset: 0x000D7287
		public MajorRegionStatusChange(TIRegionState region)
		{
			this.region = region;
		}

		// Token: 0x04001DDA RID: 7642
		public TIRegionState region;
	}
}
