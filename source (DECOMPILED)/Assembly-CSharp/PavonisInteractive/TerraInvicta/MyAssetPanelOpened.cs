using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005C7 RID: 1479
	public class MyAssetPanelOpened : GameEvent
	{
		// Token: 0x060027BF RID: 10175 RVA: 0x000D8B59 File Offset: 0x000D6D59
		public MyAssetPanelOpened(AssetPanel assetPanel, float height_px)
		{
			this.assetPanel = assetPanel;
			this.height_px = height_px;
		}

		// Token: 0x04001D79 RID: 7545
		public AssetPanel assetPanel;

		// Token: 0x04001D7A RID: 7546
		public float height_px;
	}
}
