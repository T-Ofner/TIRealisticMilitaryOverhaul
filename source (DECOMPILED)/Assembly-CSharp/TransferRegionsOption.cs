using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Tasks;

// Token: 0x020002B9 RID: 697
public class TransferRegionsOption : TIPolicyOptionWithConfirm
{
	// Token: 0x060009F8 RID: 2552 RVA: 0x00030D45 File Offset: 0x0002EF45
	public override PolicyType GetPolicyType()
	{
		return PolicyType.TransferRegionsOption;
	}

	// Token: 0x1700014C RID: 332
	// (get) Token: 0x060009F9 RID: 2553 RVA: 0x00030D49 File Offset: 0x0002EF49
	public override string PromptName
	{
		get
		{
			return "PromptRespondToTransferRegionCall";
		}
	}

	// Token: 0x060009FA RID: 2554 RVA: 0x00030D50 File Offset: 0x0002EF50
	public override bool WeakensNation()
	{
		return false;
	}

	// Token: 0x060009FB RID: 2555 RVA: 0x00030D53 File Offset: 0x0002EF53
	public override bool ImprovesRelations()
	{
		return true;
	}

	// Token: 0x060009FC RID: 2556 RVA: 0x00030D56 File Offset: 0x0002EF56
	public override float AIAgreeChance(TINationState proposingNation, TIGameState targetedRegion)
	{
		return StratPolicyResponseSelector.ChanceSurrenderRegion(proposingNation, targetedRegion.ref_region);
	}

	// Token: 0x060009FD RID: 2557 RVA: 0x00030D64 File Offset: 0x0002EF64
	public override string GetResponsePrompt(TINationState policyNation, TINationState respondingNation, TIGameState policyTarget)
	{
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".responsePrompt").ToString(), new object[]
		{
			policyNation.displayNameWithArticleCapitalized,
			policyTarget.displayName,
			policyTarget.ref_nation.displayName
		});
	}

	// Token: 0x060009FE RID: 2558 RVA: 0x00030DBB File Offset: 0x0002EFBB
	public override void PromptPolicyResponse(TINationState enactingNation, TIGameState policyTarget)
	{
		if (enactingNation.executiveFaction != null && policyTarget.ref_faction == enactingNation.executiveFaction)
		{
			this.EnactPolicy(enactingNation, policyTarget);
			return;
		}
		TIPromptQueueState.AddPromptStatic(policyTarget.ref_nation, enactingNation, policyTarget, this.PromptName, 0);
	}

	// Token: 0x060009FF RID: 2559 RVA: 0x00030DFB File Offset: 0x0002EFFB
	public override bool Allowed(TINationState nationState)
	{
		return nationState.ExecutivePowerConsolidated && this.GetPossibleTargets(nationState).Count > 0;
	}

	// Token: 0x06000A00 RID: 2560 RVA: 0x00030E16 File Offset: 0x0002F016
	public override int Importance(TINationState policyNation, TIGameState target)
	{
		return 1;
	}

	// Token: 0x06000A01 RID: 2561 RVA: 0x00030E19 File Offset: 0x0002F019
	public override string GetConfirmPrompt(TINationState enactingNation, TIGameState target)
	{
		return Loc.T(new StringBuilder(base.dataName).Append(".confirmText").ToString(), new object[]
		{
			target.displayName,
			target.ref_nation.displayName
		});
	}

	// Token: 0x06000A02 RID: 2562 RVA: 0x00030E58 File Offset: 0x0002F058
	public override IList<TIGameState> GetPossibleTargets(TINationState actingNation)
	{
		List<TIGameState> list = new List<TIGameState>();
		foreach (TIRegionState tiregionState in actingNation.ExternalClaims())
		{
			if (actingNation.CanImproveRelationsYet(tiregionState.nation) && tiregionState.nation.ExecutivePowerConsolidated && tiregionState != tiregionState.nation.capital && !tiregionState.nation.atWar && !actingNation.ClaimWillBeHostile(tiregionState) && (!actingNation.rivals.Contains(tiregionState.nation) || actingNation.CanEndRivalry(tiregionState.nation)))
			{
				if (actingNation.alienNation)
				{
					if (TIEffectsState.CheckForAnyEffectInContext(Context.CanTransferTerritoryToAliens, tiregionState.nation.executiveFaction))
					{
						list.Add(tiregionState);
					}
				}
				else
				{
					list.Add(tiregionState);
				}
			}
		}
		return list;
	}

	// Token: 0x06000A03 RID: 2563 RVA: 0x00030F44 File Offset: 0x0002F144
	public override void OnPassage(TINationState enactingNation, TIGameState policyTarget)
	{
		TINationState nation = policyTarget.ref_region.nation;
		nation.TransferRegionsControlTo(new List<TIRegionState> { policyTarget.ref_region }, enactingNation, false, true, false, true, false);
		if (enactingNation.IsRivalWith(nation) && enactingNation.CanEndRivalry(nation))
		{
			enactingNation.EndRivalry(enactingNation.executiveFaction, nation);
			return;
		}
		enactingNation.SetImproveRelationsCooldown(enactingNation.executiveFaction, nation, TemplateManager.global.improveRelationsCooldown_FormAlliance_d);
	}

	// Token: 0x06000A04 RID: 2564 RVA: 0x00030FB1 File Offset: 0x0002F1B1
	public override void EnactPolicy(TINationState enactingNation, TIGameState policyTarget)
	{
		TINotificationQueueState.LogPolicyAdopted(this, enactingNation, policyTarget, policyTarget.ref_nation, this.Importance(enactingNation, policyTarget), "", "");
		this.OnPassage(enactingNation, policyTarget);
	}
}
