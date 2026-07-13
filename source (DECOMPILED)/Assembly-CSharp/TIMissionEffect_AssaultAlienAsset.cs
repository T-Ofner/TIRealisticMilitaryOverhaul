using System;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001D7 RID: 471
public class TIMissionEffect_AssaultAlienAsset : TIMissionEffect
{
	// Token: 0x06000691 RID: 1681 RVA: 0x0001F80C File Offset: 0x0001DA0C
	public override bool HasDelayedEffect()
	{
		return true;
	}

	// Token: 0x06000692 RID: 1682 RVA: 0x0001F810 File Offset: 0x0001DA10
	public override string ApplyEffect(TIMissionState mission, TIGameState target, TIMissionOutcome outcome = TIMissionOutcome.Success)
	{
		TICouncilorState councilor = mission.councilor;
		string text = target.ref_regionAlienAsset.ResolveAssault(councilor, councilor.faction, outcome);
		if (outcome == TIMissionOutcome.CriticalFailure && (target.isRegionLandedUFO || target.isRegionAlienFacility) && mission.councilor.GetProtectors().Count == 0)
		{
			text = new StringBuilder(text).Append(" ").Append(Loc.T("TIMissionTemplate.CouncilorKilled.AssaultAlienAsset", new object[] { councilor.displayName })).ToString();
		}
		return text;
	}

	// Token: 0x06000693 RID: 1683 RVA: 0x0001F893 File Offset: 0x0001DA93
	public override void ApplyDelayedEffect(TIMissionState mission, TIGameState target, TIMissionOutcome outcome = TIMissionOutcome.Success, string dataName = "")
	{
		if (outcome == TIMissionOutcome.CriticalFailure && (target.isRegionLandedUFO || target.isRegionAlienFacility) && mission.councilor.GetProtectors().Count == 0)
		{
			mission.councilor.KillCouncilorOnMission(mission);
		}
	}
}
