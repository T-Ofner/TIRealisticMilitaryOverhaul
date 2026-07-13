using System;

namespace LapinerTools.Steam.Data
{
	// Token: 0x0200053A RID: 1338
	public class WorkshopSortModeEventArgs : EventArgsBase
	{
		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06002237 RID: 8759 RVA: 0x000B16C9 File Offset: 0x000AF8C9
		// (set) Token: 0x06002238 RID: 8760 RVA: 0x000B16D1 File Offset: 0x000AF8D1
		public WorkshopSortMode SortMode { get; set; }

		// Token: 0x06002239 RID: 8761 RVA: 0x000B16DA File Offset: 0x000AF8DA
		public WorkshopSortModeEventArgs()
		{
		}

		// Token: 0x0600223A RID: 8762 RVA: 0x000B16E2 File Offset: 0x000AF8E2
		public WorkshopSortModeEventArgs(WorkshopSortMode p_sortMode)
		{
			this.SortMode = p_sortMode;
		}

		// Token: 0x0600223B RID: 8763 RVA: 0x000B16F1 File Offset: 0x000AF8F1
		public WorkshopSortModeEventArgs(EventArgsBase p_errorEventArgs)
			: base(p_errorEventArgs)
		{
		}
	}
}
