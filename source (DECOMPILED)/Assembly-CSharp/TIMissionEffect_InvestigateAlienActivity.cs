using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001D6 RID: 470
public class TIMissionEffect_InvestigateAlienActivity : TIMissionEffect
{
	// Token: 0x0600068D RID: 1677 RVA: 0x0001F747 File Offset: 0x0001D947
	public override bool HasDelayedEffect()
	{
		return true;
	}

	// Token: 0x0600068E RID: 1678 RVA: 0x0001F74C File Offset: 0x0001D94C
	public override string ApplyEffect(TIMissionState mission, TIGameState target, TIMissionOutcome outcome = TIMissionOutcome.Success)
	{
		TICouncilorState councilor = mission.councilor;
		switch (outcome)
		{
		case TIMissionOutcome.Success:
			councilor.faction.alienInvestigations++;
			break;
		case TIMissionOutcome.CriticalSuccess:
			councilor.faction.alienInvestigations += 2;
			break;
		}
		return string.Empty;
	}

	// Token: 0x0600068F RID: 1679 RVA: 0x0001F7AC File Offset: 0x0001D9AC
	public override void ApplyDelayedEffect(TIMissionState mission, TIGameState target, TIMissionOutcome outcome = TIMissionOutcome.Success, string dataName = "")
	{
		TICouncilorState councilor = mission.councilor;
		switch (outcome)
		{
		case TIMissionOutcome.CriticalFailure:
		case TIMissionOutcome.Failure:
		case TIMissionOutcome.Aborted:
			break;
		case TIMissionOutcome.Success:
		case TIMissionOutcome.CriticalSuccess:
			if (target.isRegionAlienActivity)
			{
				target.ref_regionAlienActivity.RemoveActivity(councilor.faction);
				return;
			}
			councilor.faction.ExpireIntel(target, true);
			break;
		default:
			return;
		}
	}
}
