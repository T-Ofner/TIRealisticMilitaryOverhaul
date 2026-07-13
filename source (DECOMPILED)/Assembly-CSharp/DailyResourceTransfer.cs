using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000148 RID: 328
public class DailyResourceTransfer
{
	// Token: 0x06000509 RID: 1289 RVA: 0x00016310 File Offset: 0x00014510
	public DailyResourceTransfer(TIFactionState targetFaction, TIDateTime expiry, FactionResource resource, float value)
	{
		this.targetFaction = targetFaction;
		this.expiry = expiry;
		this.transfer = new ResourceValue(resource, value);
	}

	// Token: 0x04000232 RID: 562
	public TIFactionState targetFaction;

	// Token: 0x04000233 RID: 563
	public TIDateTime expiry;

	// Token: 0x04000234 RID: 564
	public ResourceValue transfer;
}
