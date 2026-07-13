using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Tasks;

// Token: 0x020002AF RID: 687
public class JoinFederationOption : TIPolicyOptionWithConfirm
{
	// Token: 0x060009A4 RID: 2468 RVA: 0x00030423 File Offset: 0x0002E623
	public override PolicyType GetPolicyType()
	{
		return PolicyType.JoinFederationOption;
	}

	// Token: 0x17000147 RID: 327
	// (get) Token: 0x060009A5 RID: 2469 RVA: 0x00030426 File Offset: 0x0002E626
	public override string PromptName
	{
		get
		{
			return "PromptRespondToJoinFederationCall";
		}
	}

	// Token: 0x060009A6 RID: 2470 RVA: 0x0003042D File Offset: 0x0002E62D
	public override bool ImprovesRelations()
	{
		return true;
	}

	// Token: 0x060009A7 RID: 2471 RVA: 0x00030430 File Offset: 0x0002E630
	public override bool Allowed(TINationState nationState)
	{
		return nationState.extant && (!nationState.inFederation || nationState.federation.leadNation == nationState) && !nationState.breakaway && this.GetPossibleTargets(nationState).Count > 0;
	}

	// Token: 0x060009A8 RID: 2472 RVA: 0x00030470 File Offset: 0x0002E670
	public override IList<TIGameState> GetPossibleTargets(TINationState policyNation)
	{
		if (!policyNation.inFederation)
		{
			List<TIGameState> list = (from x in GameStateManager.IterateByClass<TIFederationState>(false)
				where x.CanAddNation(policyNation)
				select x).ToList<TIFederationState>().ConvertAll<TIGameState>((TIFederationState x) => x);
			foreach (TINationState tinationState in from x in GameStateManager.AllExtantNations()
				where !x.inFederation
				select x)
			{
				if (policyNation.CanFormFederation(tinationState))
				{
					list.Add(tinationState);
				}
			}
			return list;
		}
		if (policyNation.federation.leadNation == policyNation)
		{
			return (from x in GameStateManager.AllExtantNations()
				where policyNation.federation.CanAddNation(x)
				select x).ToList<TINationState>().ConvertAll<TIGameState>((TINationState x) => x);
		}
		return new List<TIGameState>();
	}

	// Token: 0x060009A9 RID: 2473 RVA: 0x000305B0 File Offset: 0x0002E7B0
	public override void OnPassage(TINationState enactingNation, TIGameState policyTarget)
	{
		TINationState ref_nation = policyTarget.ref_nation;
		if (enactingNation.inFederation)
		{
			enactingNation.federation.AddNation(enactingNation.executiveFaction, ref_nation, false);
			return;
		}
		if (ref_nation.inFederation)
		{
			ref_nation.federation.AddNation(enactingNation.executiveFaction, enactingNation, false);
			return;
		}
		enactingNation.FormFederation(ref_nation);
	}

	// Token: 0x060009AA RID: 2474 RVA: 0x00030604 File Offset: 0x0002E804
	public override string GetResponsePrompt(TINationState policyNation, TINationState respondingNation, TIGameState policyTarget)
	{
		string text;
		string text2;
		if (policyNation.inFederation)
		{
			text = policyNation.federation.displayNameWithArticleCapitalized;
			text2 = policyTarget.ref_nation.displayNameWithArticle;
		}
		else if (policyTarget.ref_nation.inFederation)
		{
			text = policyNation.displayNameWithArticleCapitalized;
			text2 = policyTarget.ref_nation.federation.displayNameWithArticle;
		}
		else
		{
			text = policyNation.displayNameWithArticleCapitalized;
			text2 = policyTarget.ref_nation.displayNameWithArticle;
		}
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".responsePrompt").ToString(), new object[] { text, text2 });
	}

	// Token: 0x060009AB RID: 2475 RVA: 0x0003069F File Offset: 0x0002E89F
	public override float AIAgreeChance(TINationState proposingNation, TIGameState respondingPolity)
	{
		return StratPolicyResponseSelector.ChanceFederation(proposingNation, respondingPolity.ref_nation);
	}
}
