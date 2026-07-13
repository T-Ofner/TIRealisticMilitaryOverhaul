using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001E3 RID: 483
public class TIMissionEffect_Xenoform : TIMissionEffect
{
	// Token: 0x060006AC RID: 1708 RVA: 0x00020994 File Offset: 0x0001EB94
	public override string ApplyEffect(TIMissionState mission, TIGameState target, TIMissionOutcome outcome = TIMissionOutcome.Success)
	{
		if (base.MissionSuccess(outcome))
		{
			float num = 1f + TIUtilities.RandomFloatValue() * 9f + (float)((outcome == TIMissionOutcome.CriticalSuccess) ? 10 : 0);
			target.ref_region.xenoforming.ChangeXenoformingLevel(num);
			return num.ToString();
		}
		return string.Empty;
	}
}
