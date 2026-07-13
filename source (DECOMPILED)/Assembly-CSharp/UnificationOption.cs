using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Tasks;

// Token: 0x020002BA RID: 698
public class UnificationOption : TIPolicyOptionWithConfirm
{
	// Token: 0x06000A06 RID: 2566 RVA: 0x00030FE3 File Offset: 0x0002F1E3
	public override PolicyType GetPolicyType()
	{
		return PolicyType.UnificationOption;
	}

	// Token: 0x06000A07 RID: 2567 RVA: 0x00030FE6 File Offset: 0x0002F1E6
	public override bool ImprovesRelations()
	{
		return true;
	}

	// Token: 0x1700014D RID: 333
	// (get) Token: 0x06000A08 RID: 2568 RVA: 0x00030FE9 File Offset: 0x0002F1E9
	public override string PromptName
	{
		get
		{
			return "PromptRespondToUnificationCall";
		}
	}

	// Token: 0x06000A09 RID: 2569 RVA: 0x00030FF0 File Offset: 0x0002F1F0
	public override bool Allowed(TINationState nationState)
	{
		return nationState.ExecutivePowerConsolidated && base.Allowed(nationState);
	}

	// Token: 0x06000A0A RID: 2570 RVA: 0x00031003 File Offset: 0x0002F203
	public override IList<TIGameState> GetPossibleTargets(TINationState policyTarget)
	{
		return policyTarget.eligibleUnifications.ConvertAll<TIGameState>((TINationState x) => x);
	}

	// Token: 0x06000A0B RID: 2571 RVA: 0x00031030 File Offset: 0x0002F230
	public override void EnactPolicy(TINationState enactingNation, TIGameState policyTarget)
	{
		string displayNameWithArticle = policyTarget.ref_nation.displayNameWithArticle;
		string flagResource = policyTarget.ref_nation.flagResource;
		this.OnPassage(enactingNation, policyTarget);
		TINotificationQueueState.LogPolicyAdopted(this, enactingNation, policyTarget, null, this.Importance(enactingNation, policyTarget), displayNameWithArticle, flagResource);
	}

	// Token: 0x06000A0C RID: 2572 RVA: 0x00031070 File Offset: 0x0002F270
	public override void OnPassage(TINationState enactingNation, TIGameState policyTarget)
	{
		TINationState ref_nation = policyTarget.ref_nation;
		if (enactingNation.breakawayParent == ref_nation)
		{
			ref_nation.Unification(enactingNation.executiveFaction, enactingNation);
			return;
		}
		enactingNation.Unification(enactingNation.executiveFaction, policyTarget.ref_nation);
	}

	// Token: 0x06000A0D RID: 2573 RVA: 0x000310B2 File Offset: 0x0002F2B2
	public override int Importance(TINationState policyNation, TIGameState target)
	{
		return 2;
	}

	// Token: 0x06000A0E RID: 2574 RVA: 0x000310B5 File Offset: 0x0002F2B5
	public override float AIAgreeChance(TINationState proposingNation, TIGameState respondingNation)
	{
		return StratPolicyResponseSelector.ChanceUnification(proposingNation, respondingNation.ref_nation);
	}
}
