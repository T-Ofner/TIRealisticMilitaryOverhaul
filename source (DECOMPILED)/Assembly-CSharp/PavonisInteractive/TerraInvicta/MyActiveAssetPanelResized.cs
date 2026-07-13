using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005C8 RID: 1480
	public class MyActiveAssetPanelResized : GameEvent
	{
		// Token: 0x060027C0 RID: 10176 RVA: 0x000D8B6F File Offset: 0x000D6D6F
		public MyActiveAssetPanelResized(float height_px)
		{
			this.height_px = height_px;
		}

		// Token: 0x04001D7B RID: 7547
		public float height_px;
	}
}
