using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001EB RID: 491
public class TIMissionEffect_DestroyHabModule : TIMissionEffect
{
	// Token: 0x060006C0 RID: 1728 RVA: 0x0002145C File Offset: 0x0001F65C
	public override string ApplyEffect(TIMissionState mission, TIGameState target, TIMissionOutcome outcome = TIMissionOutcome.Success)
	{
		TIHabModuleState tihabModuleState = target as TIHabModuleState;
		string displayName = tihabModuleState.displayName;
		switch (outcome)
		{
		case TIMissionOutcome.CriticalFailure:
			mission.councilor.DetainCouncilor(tihabModuleState.ref_faction, 3f, 2f, true);
			break;
		case TIMissionOutcome.Success:
		case TIMissionOutcome.CriticalSuccess:
			tihabModuleState.hab.DestroyModule(mission.ref_faction, tihabModuleState, false, true, true, mission.missionTemplate.hate[(int)outcome], false, true);
			break;
		}
		return displayName;
	}
}
