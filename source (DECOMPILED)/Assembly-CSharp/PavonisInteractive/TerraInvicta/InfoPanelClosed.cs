using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005C4 RID: 1476
	public class InfoPanelClosed : GameEvent
	{
		// Token: 0x060027BC RID: 10172 RVA: 0x000D8B33 File Offset: 0x000D6D33
		public InfoPanelClosed(InfoPanel infoPanel)
		{
			this.infoPanel = infoPanel;
		}

		// Token: 0x04001D77 RID: 7543
		public InfoPanel infoPanel;
	}
}
