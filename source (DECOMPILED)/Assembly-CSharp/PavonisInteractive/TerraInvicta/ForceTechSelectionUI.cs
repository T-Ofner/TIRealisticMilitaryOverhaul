using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005D5 RID: 1493
	public class ForceTechSelectionUI : GameEvent
	{
		// Token: 0x060027CD RID: 10189 RVA: 0x000D8C32 File Offset: 0x000D6E32
		public ForceTechSelectionUI(TIFactionState councilState)
		{
			this.councilState = councilState;
		}

		// Token: 0x04001D88 RID: 7560
		public TIFactionState councilState;
	}
}
