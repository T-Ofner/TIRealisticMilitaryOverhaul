using System;

namespace LapinerTools.Steam.Data
{
	// Token: 0x02000536 RID: 1334
	public class WorkshopItemListEventArgs : EventArgsBase
	{
		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06002218 RID: 8728 RVA: 0x000B146F File Offset: 0x000AF66F
		// (set) Token: 0x06002219 RID: 8729 RVA: 0x000B1477 File Offset: 0x000AF677
		public WorkshopItemList ItemList { get; set; }

		// Token: 0x0600221A RID: 8730 RVA: 0x000B1480 File Offset: 0x000AF680
		public WorkshopItemListEventArgs()
		{
		}

		// Token: 0x0600221B RID: 8731 RVA: 0x000B1488 File Offset: 0x000AF688
		public WorkshopItemListEventArgs(EventArgsBase p_errorEventArgs)
			: base(p_errorEventArgs)
		{
		}
	}
}
