using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200060B RID: 1547
	public class XenoformingDamaged : GameEvent
	{
		// Token: 0x06002803 RID: 10243 RVA: 0x000D8FFA File Offset: 0x000D71FA
		public XenoformingDamaged(TIRegionXenoformingState xenoforming)
		{
			this.xenoforming = xenoforming;
		}

		// Token: 0x04001DCF RID: 7631
		public TIRegionXenoformingState xenoforming;
	}
}
