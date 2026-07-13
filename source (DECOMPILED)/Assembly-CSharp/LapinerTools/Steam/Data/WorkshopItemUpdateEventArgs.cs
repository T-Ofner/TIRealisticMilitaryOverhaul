using System;

namespace LapinerTools.Steam.Data
{
	// Token: 0x02000538 RID: 1336
	public class WorkshopItemUpdateEventArgs : EventArgsBase
	{
		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x0600222D RID: 8749 RVA: 0x000B1626 File Offset: 0x000AF826
		// (set) Token: 0x0600222E RID: 8750 RVA: 0x000B162E File Offset: 0x000AF82E
		public WorkshopItemUpdate Item { get; set; }

		// Token: 0x0600222F RID: 8751 RVA: 0x000B1637 File Offset: 0x000AF837
		public WorkshopItemUpdateEventArgs()
		{
		}

		// Token: 0x06002230 RID: 8752 RVA: 0x000B163F File Offset: 0x000AF83F
		public WorkshopItemUpdateEventArgs(EventArgsBase p_errorEventArgs)
			: base(p_errorEventArgs)
		{
		}
	}
}
