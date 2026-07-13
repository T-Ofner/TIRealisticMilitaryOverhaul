using System;

// Token: 0x020003F2 RID: 1010
public struct FireModeDataTemplateEntry
{
	// Token: 0x060014B0 RID: 5296 RVA: 0x0006556E File Offset: 0x0006376E
	public FireModeDataTemplateEntry(int slot, FireMode fireMode)
	{
		this.slot = slot;
		this.fireMode = fireMode;
	}

	// Token: 0x0400121C RID: 4636
	public int slot;

	// Token: 0x0400121D RID: 4637
	public FireMode fireMode;
}
