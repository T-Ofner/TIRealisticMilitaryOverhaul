using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005D4 RID: 1492
	public class ForceProjectSelectionUI : GameEvent
	{
		// Token: 0x060027CC RID: 10188 RVA: 0x000D8C23 File Offset: 0x000D6E23
		public ForceProjectSelectionUI(TIFactionState councilState)
		{
			this.councilState = councilState;
		}

		// Token: 0x04001D87 RID: 7559
		public TIFactionState councilState;
	}
}
