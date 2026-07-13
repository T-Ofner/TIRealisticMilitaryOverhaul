using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002B1 RID: 689
public class PeacefulBreakupOption : TIPolicyOption
{
	// Token: 0x060009B5 RID: 2485 RVA: 0x0003072A File Offset: 0x0002E92A
	public override PolicyType GetPolicyType()
	{
		return PolicyType.PeacefulBreakupOption;
	}

	// Token: 0x060009B6 RID: 2486 RVA: 0x0003072E File Offset: 0x0002E92E
	public override bool WeakensNation()
	{
		return true;
	}

	// Token: 0x060009B7 RID: 2487 RVA: 0x00030731 File Offset: 0x0002E931
	public override bool Allowed(TINationState nationState)
	{
		return nationState.ExecutivePowerConsolidated && this.GetPossibleTargets(nationState).Count > 0;
	}

	// Token: 0x060009B8 RID: 2488 RVA: 0x0003074C File Offset: 0x0002E94C
	public override IList<TIGameState> GetPossibleTargets(TINationState policyTarget)
	{
		List<TIGameState> list = new List<TIGameState>();
		foreach (TINationState tinationState in GameStateManager.AllHumanNations())
		{
			if (tinationState.extant && tinationState.breakawayParent == policyTarget)
			{
				list.Add(tinationState);
			}
			else if (policyTarget.regions.Count > 1 && !tinationState.extant && tinationState.originalCapital != policyTarget.capital && policyTarget.regions.Contains(tinationState.originalCapital) && tinationState.claims.Contains(tinationState.originalCapital))
			{
				list.Add(tinationState);
			}
		}
		return list;
	}

	// Token: 0x060009B9 RID: 2489 RVA: 0x00030810 File Offset: 0x0002EA10
	public override void OnPassage(TINationState enactingNation, TIGameState policyTarget)
	{
		if (policyTarget.ref_nation.breakawayParent == enactingNation)
		{
			enactingNation.ReleaseBreakaway(enactingNation.executiveFaction, policyTarget.ref_nation, true);
			return;
		}
		enactingNation.ReleaseNation(enactingNation.executiveFaction, policyTarget.ref_nation, true);
	}

	// Token: 0x060009BA RID: 2490 RVA: 0x0003084C File Offset: 0x0002EA4C
	public override int Importance(TINationState policyNation, TIGameState target)
	{
		return 2;
	}
}
