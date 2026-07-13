using System;

namespace LapinerTools.Steam.Data
{
	// Token: 0x02000534 RID: 1332
	public class WorkshopItemEventArgs : EventArgsBase
	{
		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06002200 RID: 8704 RVA: 0x000B1347 File Offset: 0x000AF547
		// (set) Token: 0x06002201 RID: 8705 RVA: 0x000B134F File Offset: 0x000AF54F
		public WorkshopItem Item { get; set; }

		// Token: 0x06002202 RID: 8706 RVA: 0x000B1358 File Offset: 0x000AF558
		public WorkshopItemEventArgs()
		{
		}

		// Token: 0x06002203 RID: 8707 RVA: 0x000B1360 File Offset: 0x000AF560
		public WorkshopItemEventArgs(WorkshopItem p_item)
		{
			this.Item = p_item;
		}

		// Token: 0x06002204 RID: 8708 RVA: 0x000B136F File Offset: 0x000AF56F
		public WorkshopItemEventArgs(EventArgsBase p_errorEventArgs)
			: base(p_errorEventArgs)
		{
		}
	}
}
