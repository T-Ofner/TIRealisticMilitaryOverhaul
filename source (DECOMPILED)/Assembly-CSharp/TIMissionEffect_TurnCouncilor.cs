using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001CD RID: 461
public class TIMissionEffect_TurnCouncilor : TIMissionEffect
{
	// Token: 0x06000679 RID: 1657 RVA: 0x0001E6D0 File Offset: 0x0001C8D0
	public override string ApplyEffect(TIMissionState mission, TIGameState target, TIMissionOutcome outcome = TIMissionOutcome.Success)
	{
		if (outcome == TIMissionOutcome.CriticalSuccess)
		{
			float num = target.ref_faction.GetDailyIncome(FactionResource.Research, false, false) * 30f;
			mission.councilor.faction.AddToCurrentResource(num, FactionResource.Research, false, "Turn Councilor");
			return num.ToString("N0");
		}
		return string.Empty;
	}

	// Token: 0x0600067A RID: 1658 RVA: 0x0001E721 File Offset: 0x0001C921
	public override bool HasDelayedEffect()
	{
		return true;
	}

	// Token: 0x0600067B RID: 1659 RVA: 0x0001E724 File Offset: 0x0001C924
	public override void ApplyDelayedEffect(TIMissionState mission, TIGameState target, TIMissionOutcome outcome = TIMissionOutcome.Success, string dataName = "")
	{
		if (base.MissionSuccess(outcome))
		{
			target.ref_councilor.TurnCouncilor(mission.councilor.faction);
		}
	}
}
