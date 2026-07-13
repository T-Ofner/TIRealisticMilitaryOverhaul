using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001C3 RID: 451
public class TIMissionCost_FlatOnEarth : TIMissionCost_Flat
{
	// Token: 0x0600065D RID: 1629 RVA: 0x0001D496 File Offset: 0x0001B696
	public override bool MeetsCondition(TICouncilorState councilor)
	{
		return councilor != null && councilor.OnEarth;
	}
}
