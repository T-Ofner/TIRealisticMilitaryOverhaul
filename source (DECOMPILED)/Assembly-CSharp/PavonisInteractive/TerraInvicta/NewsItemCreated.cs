using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000625 RID: 1573
	public class NewsItemCreated : GameEvent
	{
		// Token: 0x0600281D RID: 10269 RVA: 0x000D91DB File Offset: 0x000D73DB
		public NewsItemCreated(NotificationQueueItem newItem, NotificationSummaryItem newSummary)
		{
			this.newItem = newItem;
			this.newSummary = newSummary;
		}

		// Token: 0x04001DF6 RID: 7670
		public NotificationQueueItem newItem;

		// Token: 0x04001DF7 RID: 7671
		public NotificationSummaryItem newSummary;
	}
}
