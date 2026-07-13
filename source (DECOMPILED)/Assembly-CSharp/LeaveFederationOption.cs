using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Tasks;

// Token: 0x020002B8 RID: 696
public class LeaveFederationOption : TIPolicyOptionWithConfirm
{
	// Token: 0x1700014A RID: 330
	// (get) Token: 0x060009EA RID: 2538 RVA: 0x00030BB5 File Offset: 0x0002EDB5
	public override string PromptName
	{
		get
		{
			return "PromptNationLeavesDarkFederation_Policy";
		}
	}

	// Token: 0x060009EB RID: 2539 RVA: 0x00030BBC File Offset: 0x0002EDBC
	public override PolicyType GetPolicyType()
	{
		return PolicyType.LeaveFederationOption;
	}

	// Token: 0x060009EC RID: 2540 RVA: 0x00030BBF File Offset: 0x0002EDBF
	public override bool DegradesRelations()
	{
		return true;
	}

	// Token: 0x060009ED RID: 2541 RVA: 0x00030BC2 File Offset: 0x0002EDC2
	public override bool RequiresTargets()
	{
		return true;
	}

	// Token: 0x1700014B RID: 331
	// (get) Token: 0x060009EE RID: 2542 RVA: 0x00030BC5 File Offset: 0x0002EDC5
	public override bool TargetsMyFederation
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060009EF RID: 2543 RVA: 0x00030BC8 File Offset: 0x0002EDC8
	public override bool Allowed(TINationState nationState)
	{
		return nationState.extant && nationState.CanLeaveFederation();
	}

	// Token: 0x060009F0 RID: 2544 RVA: 0x00030BDA File Offset: 0x0002EDDA
	public override float AIAgreeChance(TINationState proposingNation, TIGameState fedLeader)
	{
		if (proposingNation.federation.hegemonicFederation)
		{
			return StratPolicyResponseSelector.ChanceAllowDarkFederationDeparture(proposingNation);
		}
		return 1f;
	}

	// Token: 0x060009F1 RID: 2545 RVA: 0x00030BF5 File Offset: 0x0002EDF5
	public override IList<TIGameState> GetPossibleTargets(TINationState policyTarget)
	{
		if (policyTarget.extant)
		{
			return new List<TIGameState>(1) { policyTarget.federation };
		}
		return new List<TIGameState>();
	}

	// Token: 0x060009F2 RID: 2546 RVA: 0x00030C18 File Offset: 0x0002EE18
	public override string GetResponsePrompt(TINationState policyNation, TINationState respondingNation, TIGameState policyTarget)
	{
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".responsePrompt").ToString(), new object[]
		{
			policyNation.displayNameWithArticleAndPlacePrep,
			policyTarget.ref_nation.federation.displayNameWithArticle,
			policyTarget.ref_nation.federation.leadNation.displayName
		});
	}

	// Token: 0x060009F3 RID: 2547 RVA: 0x00030C83 File Offset: 0x0002EE83
	public override void OnPassage(TINationState enactingNation, TIGameState policyTarget)
	{
		enactingNation.federation.RemoveNation(enactingNation.executiveFaction, enactingNation, true);
	}

	// Token: 0x060009F4 RID: 2548 RVA: 0x00030C98 File Offset: 0x0002EE98
	public override void PromptPolicyResponse(TINationState enactingNation, TIGameState policyTarget)
	{
		if (!enactingNation.federation.hegemonicFederation || (enactingNation.executiveFaction != null && policyTarget.ref_faction == enactingNation.executiveFaction))
		{
			this.EnactPolicy(enactingNation, policyTarget);
			return;
		}
		TIPromptQueueState.AddPromptStatic(policyTarget.ref_nation, enactingNation, policyTarget, this.PromptName, 0);
	}

	// Token: 0x060009F5 RID: 2549 RVA: 0x00030CF0 File Offset: 0x0002EEF0
	public override void DeclinePolicy(TINationState enactingNation, TIGameState policyTarget)
	{
		TINotificationQueueState.LogPolicyDeclined(this, enactingNation, policyTarget as TINationState);
		if (enactingNation.federation.hegemonicFederation)
		{
			enactingNation.federation.RecordAttemptToLeaveDarkFederation(enactingNation);
		}
	}

	// Token: 0x060009F6 RID: 2550 RVA: 0x00030D18 File Offset: 0x0002EF18
	public override void EnactPolicy(TINationState enactingNation, TIGameState policyTarget)
	{
		TINotificationQueueState.LogPolicyAdopted(this, enactingNation, policyTarget, null, this.Importance(enactingNation, policyTarget), "", "");
		this.OnPassage(enactingNation, policyTarget);
	}
}
