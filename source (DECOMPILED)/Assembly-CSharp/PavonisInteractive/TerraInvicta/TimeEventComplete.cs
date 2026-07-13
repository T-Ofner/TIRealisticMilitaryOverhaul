using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200069D RID: 1693
	public class TimeEventComplete : GameEvent
	{
		// Token: 0x0600289C RID: 10396 RVA: 0x000D9B19 File Offset: 0x000D7D19
		public TimeEventComplete(TIGameState eventObject = null, TIDataTemplate eventDataTemplate = null)
		{
			this.eventObject = eventObject;
			this.eventDataTemplate = eventDataTemplate;
		}

		// Token: 0x04001E97 RID: 7831
		public TIGameState eventObject;

		// Token: 0x04001E98 RID: 7832
		public TIDataTemplate eventDataTemplate;
	}
}
