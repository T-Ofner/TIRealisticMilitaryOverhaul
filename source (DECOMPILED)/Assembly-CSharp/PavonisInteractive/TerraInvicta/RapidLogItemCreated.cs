using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000626 RID: 1574
	public class RapidLogItemCreated : GameEvent
	{
		// Token: 0x0600281E RID: 10270 RVA: 0x000D91F1 File Offset: 0x000D73F1
		public RapidLogItemCreated(NotificationSummaryItem newSummary)
		{
			this.newSummary = newSummary;
		}

		// Token: 0x04001DF8 RID: 7672
		public NotificationSummaryItem newSummary;
	}
}
