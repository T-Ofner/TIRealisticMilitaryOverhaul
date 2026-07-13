using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001C2 RID: 450
public class TIMissionCost_Flat : TIMissionCost
{
	// Token: 0x0600065B RID: 1627 RVA: 0x0001D477 File Offset: 0x0001B677
	public override float GetCost(float bonus, TICouncilorState councilor = null, TIGameState scalingState = null)
	{
		if (!this.MeetsCondition(councilor))
		{
			return 0f;
		}
		return this.value;
	}
}
