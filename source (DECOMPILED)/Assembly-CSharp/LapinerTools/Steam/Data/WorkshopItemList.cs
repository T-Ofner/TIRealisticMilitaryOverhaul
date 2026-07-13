using System;
using System.Collections.Generic;

namespace LapinerTools.Steam.Data
{
	// Token: 0x02000535 RID: 1333
	public class WorkshopItemList
	{
		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06002205 RID: 8709 RVA: 0x000B1378 File Offset: 0x000AF578
		// (set) Token: 0x06002206 RID: 8710 RVA: 0x000B1380 File Offset: 0x000AF580
		public uint Page { get; set; }

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06002207 RID: 8711 RVA: 0x000B1389 File Offset: 0x000AF589
		// (set) Token: 0x06002208 RID: 8712 RVA: 0x000B1391 File Offset: 0x000AF591
		public uint PagesItems { get; set; }

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06002209 RID: 8713 RVA: 0x000B139A File Offset: 0x000AF59A
		// (set) Token: 0x0600220A RID: 8714 RVA: 0x000B13A2 File Offset: 0x000AF5A2
		public List<WorkshopItem> Items { get; set; }

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x0600220B RID: 8715 RVA: 0x000B13AB File Offset: 0x000AF5AB
		// (set) Token: 0x0600220C RID: 8716 RVA: 0x000B13B3 File Offset: 0x000AF5B3
		public uint PagesItemsFavorited { get; set; }

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x0600220D RID: 8717 RVA: 0x000B13BC File Offset: 0x000AF5BC
		// (set) Token: 0x0600220E RID: 8718 RVA: 0x000B13C4 File Offset: 0x000AF5C4
		public List<WorkshopItem> ItemsFavorited { get; set; }

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x0600220F RID: 8719 RVA: 0x000B13CD File Offset: 0x000AF5CD
		// (set) Token: 0x06002210 RID: 8720 RVA: 0x000B13D5 File Offset: 0x000AF5D5
		public uint PagesItemsSubscribed { get; set; }

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06002211 RID: 8721 RVA: 0x000B13DE File Offset: 0x000AF5DE
		// (set) Token: 0x06002212 RID: 8722 RVA: 0x000B13E6 File Offset: 0x000AF5E6
		public List<WorkshopItem> ItemsSubscribed { get; set; }

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06002213 RID: 8723 RVA: 0x000B13EF File Offset: 0x000AF5EF
		// (set) Token: 0x06002214 RID: 8724 RVA: 0x000B13F7 File Offset: 0x000AF5F7
		public uint PagesItemsVoted { get; set; }

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06002215 RID: 8725 RVA: 0x000B1400 File Offset: 0x000AF600
		// (set) Token: 0x06002216 RID: 8726 RVA: 0x000B1408 File Offset: 0x000AF608
		public List<WorkshopItem> ItemsVoted { get; set; }

		// Token: 0x06002217 RID: 8727 RVA: 0x000B1414 File Offset: 0x000AF614
		public WorkshopItemList()
		{
			this.Page = 1U;
			this.PagesItems = 1U;
			this.Items = new List<WorkshopItem>();
			this.PagesItemsFavorited = 1U;
			this.ItemsFavorited = new List<WorkshopItem>();
			this.PagesItemsVoted = 1U;
			this.ItemsVoted = new List<WorkshopItem>();
			this.ItemsSubscribed = new List<WorkshopItem>();
		}
	}
}
