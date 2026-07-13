using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005C9 RID: 1481
	public class MyAssetPanelClosed : GameEvent
	{
		// Token: 0x060027C1 RID: 10177 RVA: 0x000D8B7E File Offset: 0x000D6D7E
		public MyAssetPanelClosed(AssetPanel assetPanel)
		{
			this.assetPanel = assetPanel;
		}

		// Token: 0x04001D7C RID: 7548
		public AssetPanel assetPanel;
	}
}
