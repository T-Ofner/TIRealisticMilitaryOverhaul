using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Tasks;

// Token: 0x020002BC RID: 700
public class ProposeAllianceOption : TIPolicyOptionWithConfirm
{
	// Token: 0x06000A19 RID: 2585 RVA: 0x00031134 File Offset: 0x0002F334
	public override PolicyType GetPolicyType()
	{
		return PolicyType.ProposeAllianceOption;
	}

	// Token: 0x06000A1A RID: 2586 RVA: 0x00031137 File Offset: 0x0002F337
	public override bool ImprovesRelations()
	{
		return true;
	}

	// Token: 0x06000A1B RID: 2587 RVA: 0x0003113A File Offset: 0x0002F33A
	public override bool HandledAtFactionLevel()
	{
		return true;
	}

	// Token: 0x17000150 RID: 336
	// (get) Token: 0x06000A1C RID: 2588 RVA: 0x0003113D File Offset: 0x0002F33D
	public override RelationChange relationChange
	{
		get
		{
			return RelationChange.NormalToAlly;
		}
	}

	// Token: 0x17000151 RID: 337
	// (get) Token: 0x06000A1D RID: 2589 RVA: 0x00031140 File Offset: 0x0002F340
	public override string PromptName
	{
		get
		{
			return "PromptRespondToFormAllianceCall";
		}
	}

	// Token: 0x06000A1E RID: 2590 RVA: 0x00031147 File Offset: 0x0002F347
	public override IList<TIGameState> GetPossibleTargets(TINationState policyTarget)
	{
		return policyTarget.eligibleAlliances.ConvertAll<TIGameState>((TINationState x) => x);
	}

	// Token: 0x06000A1F RID: 2591 RVA: 0x00031173 File Offset: 0x0002F373
	public override void OnPassage(TINationState enactingNation, TIGameState policyTarget)
	{
		enactingNation.InitiateAlliance(enactingNation.executiveFaction, policyTarget as TINationState);
	}

	// Token: 0x06000A20 RID: 2592 RVA: 0x00031188 File Offset: 0x0002F388
	public override void DeclinePolicy(TINationState enactingNation, TIGameState policyTarget)
	{
		base.DeclinePolicy(enactingNation, policyTarget);
		foreach (TIArmyState tiarmyState in enactingNation.armies)
		{
			if (policyTarget.ref_nation.regions.Contains(tiarmyState.currentRegion))
			{
				tiarmyState.TeleportArmyFromIllegalRegion();
			}
		}
	}

	// Token: 0x06000A21 RID: 2593 RVA: 0x000311FC File Offset: 0x0002F3FC
	public override float AIAgreeChance(TINationState proposingNation, TIGameState respondingNation)
	{
		return StratPolicyResponseSelector.ChanceFormAlliance(proposingNation, respondingNation.ref_nation);
	}
}
