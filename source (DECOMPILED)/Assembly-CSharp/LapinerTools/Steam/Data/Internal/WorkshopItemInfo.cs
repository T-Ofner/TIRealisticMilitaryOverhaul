using System;

namespace LapinerTools.Steam.Data.Internal
{
	// Token: 0x0200053C RID: 1340
	public class WorkshopItemInfo
	{
		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06002247 RID: 8775 RVA: 0x000B1A21 File Offset: 0x000AFC21
		// (set) Token: 0x06002248 RID: 8776 RVA: 0x000B1A29 File Offset: 0x000AFC29
		public ulong PublishedFileId { get; set; }

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06002249 RID: 8777 RVA: 0x000B1A32 File Offset: 0x000AFC32
		// (set) Token: 0x0600224A RID: 8778 RVA: 0x000B1A3A File Offset: 0x000AFC3A
		public string Name { get; set; }

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x0600224B RID: 8779 RVA: 0x000B1A43 File Offset: 0x000AFC43
		// (set) Token: 0x0600224C RID: 8780 RVA: 0x000B1A4B File Offset: 0x000AFC4B
		public string Description { get; set; }

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x0600224D RID: 8781 RVA: 0x000B1A54 File Offset: 0x000AFC54
		// (set) Token: 0x0600224E RID: 8782 RVA: 0x000B1A5C File Offset: 0x000AFC5C
		public string IconFileName { get; set; }

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x0600224F RID: 8783 RVA: 0x000B1A65 File Offset: 0x000AFC65
		// (set) Token: 0x06002250 RID: 8784 RVA: 0x000B1A6D File Offset: 0x000AFC6D
		public string[] Tags { get; set; }
	}
}
