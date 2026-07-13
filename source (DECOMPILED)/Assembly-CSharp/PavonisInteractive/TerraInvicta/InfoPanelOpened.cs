using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005C3 RID: 1475
	public class InfoPanelOpened : GameEvent
	{
		// Token: 0x060027BB RID: 10171 RVA: 0x000D8B1D File Offset: 0x000D6D1D
		public InfoPanelOpened(InfoPanel infoPanel, float height_px)
		{
			this.infoPanel = infoPanel;
			this.height_px = height_px;
		}

		// Token: 0x04001D75 RID: 7541
		public InfoPanel infoPanel;

		// Token: 0x04001D76 RID: 7542
		public float height_px;
	}
}
