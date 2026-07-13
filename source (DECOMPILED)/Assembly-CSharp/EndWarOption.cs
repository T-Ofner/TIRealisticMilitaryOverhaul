using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Tasks;
using UnityEngine;

// Token: 0x020002BD RID: 701
public class EndWarOption : TIPolicyOptionWithConfirm
{
	// Token: 0x06000A23 RID: 2595 RVA: 0x00031212 File Offset: 0x0002F412
	public override PolicyType GetPolicyType()
	{
		return PolicyType.EndWarOption;
	}

	// Token: 0x06000A24 RID: 2596 RVA: 0x00031215 File Offset: 0x0002F415
	public override bool ImprovesRelations()
	{
		return true;
	}

	// Token: 0x17000152 RID: 338
	// (get) Token: 0x06000A25 RID: 2597 RVA: 0x00031218 File Offset: 0x0002F418
	public override string PromptName
	{
		get
		{
			return "PromptRespondToEndWarCall";
		}
	}

	// Token: 0x17000153 RID: 339
	// (get) Token: 0x06000A26 RID: 2598 RVA: 0x0003121F File Offset: 0x0002F41F
	public override bool EnactAgainstRelatedState
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000A27 RID: 2599 RVA: 0x00031224 File Offset: 0x0002F424
	public override float AIAgreeChance_Prospective(TINationState proposingNation, TIGameState respondingState)
	{
		float num = base.AIAgreeChance_Prospective(proposingNation, respondingState);
		int num2 = 90;
		TIDateTime timeoutDate = TITimeState.Now();
		timeoutDate.AddDays((float)(-(float)num2));
		int num3 = (from x in respondingState.ref_war.GetPeaceOffers(proposingNation)
			where x >= timeoutDate
			select x).Count<TIDateTime>();
		float num4 = Mathf.Pow(0.1f, (float)num3);
		return num * num4;
	}

	// Token: 0x06000A28 RID: 2600 RVA: 0x0003128D File Offset: 0x0002F48D
	public override void OnConfirm(TINationState enactingNation, TIGameState policyTarget)
	{
		(policyTarget as TIWarState).LogPeaceOffer(enactingNation);
		base.OnConfirm(enactingNation, policyTarget);
	}

	// Token: 0x06000A29 RID: 2601 RVA: 0x000312A4 File Offset: 0x0002F4A4
	public override void EnactPolicy(TINationState enactingNation, TIGameState policyTarget)
	{
		TINationState tinationState = policyTarget.ref_war.EnemyWarLeader(enactingNation, false);
		TINotificationQueueState.LogPolicyAdopted(this, enactingNation, tinationState, policyTarget, this.Importance(enactingNation, policyTarget), "", "");
		this.OnPassage(enactingNation, policyTarget);
	}

	// Token: 0x06000A2A RID: 2602 RVA: 0x000312E2 File Offset: 0x0002F4E2
	public override bool Allowed(TINationState nation)
	{
		return nation.atWar;
	}

	// Token: 0x06000A2B RID: 2603 RVA: 0x000312EA File Offset: 0x0002F4EA
	public override IList<TIGameState> GetPossibleTargets(TINationState policyTarget)
	{
		return policyTarget.currentWarStates.ConvertAll<TIGameState>((TIWarState x) => x);
	}

	// Token: 0x06000A2C RID: 2604 RVA: 0x00031316 File Offset: 0x0002F516
	public override void OnPassage(TINationState enactingNation, TIGameState policyTarget)
	{
		enactingNation.WhitePeace(enactingNation.executiveFaction, policyTarget.ref_war, true);
	}

	// Token: 0x06000A2D RID: 2605 RVA: 0x0003132B File Offset: 0x0002F52B
	public override void PromptPolicyResponse(TINationState enactingNation, TIGameState policyTarget)
	{
		TIPromptQueueState.AddPromptStatic(policyTarget.ref_war.EnemyWarLeader(enactingNation, false), enactingNation, policyTarget, this.PromptName, 0);
	}

	// Token: 0x06000A2E RID: 2606 RVA: 0x00031348 File Offset: 0x0002F548
	public override string GetConfirmPrompt(TINationState enactingNation, TIGameState target)
	{
		TIWarState ref_war = target.ref_war;
		string text = TIUtilities.ConstructTextList(new List<TINationState>(ref_war.EnemyAlliance(enactingNation)).ConvertAll<TIGameState>((TINationState x) => x), false, false);
		float num = enactingNation.CohesionLossFromWhitePeace(ref_war);
		StringBuilder stringBuilder = new StringBuilder();
		if (ref_war.AllianceWarLeader(enactingNation) == enactingNation)
		{
			stringBuilder.AppendLine(Loc.T(new StringBuilder(base.GetType().Name).Append(".confirmTextLeader").ToString(), new object[] { text, ref_war.displayName }));
		}
		else
		{
			stringBuilder.AppendLine(Loc.T(new StringBuilder(base.GetType().Name).Append(".confirmTextSeparatePeace").ToString(), new object[] { text, ref_war.displayName }));
		}
		if (num != 0f)
		{
			stringBuilder.AppendLine().AppendLine(Loc.T(new StringBuilder(base.GetType().Name).Append(".cohesionLoss").ToString(), new object[]
			{
				enactingNation.displayNameWithArticleCapitalized,
				(-num).ToString("N2")
			}));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000A2F RID: 2607 RVA: 0x00031490 File Offset: 0x0002F690
	public override string GetResponsePrompt(TINationState policyNation, TINationState respondingNation, TIGameState policyTarget)
	{
		TIWarState ref_war = policyTarget.ref_war;
		string text = TIUtilities.ConstructTextList(new List<TINationState>(ref_war.EnemyAlliance(policyNation)).ConvertAll<TIGameState>((TINationState x) => x), false, false);
		float num = respondingNation.CohesionLossFromWhitePeace(ref_war);
		StringBuilder stringBuilder = new StringBuilder();
		if (ref_war.AllianceWarLeader(policyNation) == policyNation)
		{
			stringBuilder.AppendLine(Loc.T(new StringBuilder(base.GetType().Name).Append(".responsePromptLeader").ToString(), new object[] { policyNation.displayNameWithArticleCapitalized, text, ref_war.displayName }));
		}
		else
		{
			stringBuilder.AppendLine(Loc.T(new StringBuilder(base.GetType().Name).Append(".responsePromptSeparatePeace").ToString(), new object[] { policyNation.displayNameWithArticleCapitalized, text, ref_war.displayName }));
		}
		if (num != 0f)
		{
			stringBuilder.AppendLine().AppendLine(Loc.T(new StringBuilder(base.GetType().Name).Append(".cohesionLoss").ToString(), new object[]
			{
				respondingNation.displayNameWithArticleCapitalized,
				(-num).ToString("N2")
			}));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000A30 RID: 2608 RVA: 0x000315E9 File Offset: 0x0002F7E9
	public override int Importance(TINationState policyNation, TIGameState target)
	{
		return 2;
	}

	// Token: 0x06000A31 RID: 2609 RVA: 0x000315EC File Offset: 0x0002F7EC
	public override float AIAgreeChance(TINationState proposingNation, TIGameState war)
	{
		return StratPolicyResponseSelector.ChanceEndWar(proposingNation, war.ref_war);
	}
}
