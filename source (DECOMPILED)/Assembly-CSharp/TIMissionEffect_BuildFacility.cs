using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001E5 RID: 485
public class TIMissionEffect_BuildFacility : TIMissionEffect
{
	// Token: 0x060006B0 RID: 1712 RVA: 0x00020ABA File Offset: 0x0001ECBA
	public override string ApplyEffect(TIMissionState mission, TIGameState target, TIMissionOutcome outcome = TIMissionOutcome.Success)
	{
		target.ref_region.alienFacility.BuildFacility();
		return string.Empty;
	}
}
