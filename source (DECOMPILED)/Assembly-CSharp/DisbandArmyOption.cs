using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002B6 RID: 694
public class DisbandArmyOption : TIPolicyOption
{
	// Token: 0x060009DB RID: 2523 RVA: 0x00030A41 File Offset: 0x0002EC41
	public override PolicyType GetPolicyType()
	{
		return PolicyType.DisbandArmyOption;
	}

	// Token: 0x060009DC RID: 2524 RVA: 0x00030A45 File Offset: 0x0002EC45
	public override bool WeakensNation()
	{
		return true;
	}

	// Token: 0x060009DD RID: 2525 RVA: 0x00030A48 File Offset: 0x0002EC48
	public override bool Allowed(TINationState nationState)
	{
		return this.GetPossibleTargets(nationState).Count > 0 && nationState.ExecutivePowerConsolidated;
	}

	// Token: 0x060009DE RID: 2526 RVA: 0x00030A64 File Offset: 0x0002EC64
	public override IList<TIGameState> GetPossibleTargets(TINationState policyTarget)
	{
		return (from candidateArmy in policyTarget.armies
			where candidateArmy.faction == null || candidateArmy.faction == policyTarget.executiveFaction
			where candidateArmy.InFriendlyRegion
			where !candidateArmy.AlienMegafaunaArmy
			select candidateArmy).ToList<TIArmyState>().ConvertAll<TIGameState>((TIArmyState x) => x);
	}

	// Token: 0x060009DF RID: 2527 RVA: 0x00030B0B File Offset: 0x0002ED0B
	public override void EnactPolicy(TINationState enactingNation, TIGameState policyTarget)
	{
		TINotificationQueueState.LogPolicyAdopted(this, enactingNation, policyTarget, null, this.Importance(enactingNation, policyTarget), "", "");
		this.OnPassage(enactingNation, policyTarget);
	}

	// Token: 0x060009E0 RID: 2528 RVA: 0x00030B30 File Offset: 0x0002ED30
	public override void OnPassage(TINationState enactingNation, TIGameState policyTarget)
	{
		(policyTarget as TIArmyState).Disband();
	}
}
