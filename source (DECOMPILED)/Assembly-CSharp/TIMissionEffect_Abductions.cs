using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x020001DF RID: 479
public class TIMissionEffect_Abductions : TIMissionEffect
{
	// Token: 0x060006A4 RID: 1700 RVA: 0x0002038C File Offset: 0x0001E58C
	public override string ApplyEffect(TIMissionState mission, TIGameState target, TIMissionOutcome outcome = TIMissionOutcome.Success)
	{
		TICouncilorState councilor = mission.councilor;
		TIRegionState ref_region = target.ref_region;
		switch (outcome)
		{
		case TIMissionOutcome.Success:
			ref_region.ConductAbductions(councilor.faction, Mathf.CeilToInt(2f / TIMissionPhaseState.phasesPerMonth));
			councilor.faction.AddToCurrentResource(TemplateManager.global.moneyGainFromAbductions_Success, FactionResource.Money, false, null);
			break;
		case TIMissionOutcome.CriticalSuccess:
			ref_region.ConductAbductions(councilor.faction, Mathf.CeilToInt(4f / TIMissionPhaseState.phasesPerMonth));
			councilor.faction.AddToCurrentResource(TemplateManager.global.moneyGainFromAbductions_CriticalSuccess, FactionResource.Money, false, null);
			break;
		}
		return string.Empty;
	}
}
