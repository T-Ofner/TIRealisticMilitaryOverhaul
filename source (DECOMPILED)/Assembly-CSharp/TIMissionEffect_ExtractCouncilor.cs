using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001EC RID: 492
public class TIMissionEffect_ExtractCouncilor : TIMissionEffect
{
	// Token: 0x060006C2 RID: 1730 RVA: 0x000214E4 File Offset: 0x0001F6E4
	public override string ApplyEffect(TIMissionState mission, TIGameState target, TIMissionOutcome outcome = TIMissionOutcome.Success)
	{
		TICouncilorState ref_councilor = target.ref_councilor;
		switch (outcome)
		{
		case TIMissionOutcome.CriticalFailure:
			mission.councilor.DetainCouncilor(ref_councilor.detainingFaction, 2f, 1f, true);
			break;
		case TIMissionOutcome.Success:
			ref_councilor.ReleaseCouncilor(false);
			break;
		case TIMissionOutcome.CriticalSuccess:
			mission.councilor.faction.GainIntel(ref_councilor.detainingFaction, 20f, null, false);
			ref_councilor.ReleaseCouncilor(false);
			break;
		}
		return string.Empty;
	}
}
