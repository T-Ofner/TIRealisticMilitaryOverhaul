using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001C0 RID: 448
public abstract class TIMissionCost
{
	// Token: 0x06000656 RID: 1622
	public abstract float GetCost(float bonus, TICouncilorState councilor = null, TIGameState scalingState = null);

	// Token: 0x06000657 RID: 1623 RVA: 0x0001D3FE File Offset: 0x0001B5FE
	public virtual bool MeetsCondition(TICouncilorState councilor)
	{
		return true;
	}

	// Token: 0x040005FB RID: 1531
	public FactionResource resourceType;

	// Token: 0x040005FC RID: 1532
	public float value;
}
