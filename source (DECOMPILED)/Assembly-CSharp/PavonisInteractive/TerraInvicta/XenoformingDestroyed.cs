using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200060C RID: 1548
	public class XenoformingDestroyed : GameEvent
	{
		// Token: 0x06002804 RID: 10244 RVA: 0x000D9009 File Offset: 0x000D7209
		public XenoformingDestroyed(TIRegionXenoformingState xenoforming)
		{
			this.xenoforming = xenoforming;
		}

		// Token: 0x04001DD0 RID: 7632
		public TIRegionXenoformingState xenoforming;
	}
}
