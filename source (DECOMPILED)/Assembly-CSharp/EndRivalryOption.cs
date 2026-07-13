using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Tasks;

// Token: 0x020002BB RID: 699
public class EndRivalryOption : TIPolicyOptionWithConfirm
{
	// Token: 0x06000A10 RID: 2576 RVA: 0x000310CB File Offset: 0x0002F2CB
	public override PolicyType GetPolicyType()
	{
		return PolicyType.EndRivalryOption;
	}

	// Token: 0x06000A11 RID: 2577 RVA: 0x000310CE File Offset: 0x0002F2CE
	public override bool ImprovesRelations()
	{
		return true;
	}

	// Token: 0x06000A12 RID: 2578 RVA: 0x000310D1 File Offset: 0x0002F2D1
	public override bool HandledAtFactionLevel()
	{
		return true;
	}

	// Token: 0x1700014E RID: 334
	// (get) Token: 0x06000A13 RID: 2579 RVA: 0x000310D4 File Offset: 0x0002F2D4
	public override RelationChange relationChange
	{
		get
		{
			return RelationChange.RivalToNormal;
		}
	}

	// Token: 0x1700014F RID: 335
	// (get) Token: 0x06000A14 RID: 2580 RVA: 0x000310D7 File Offset: 0x0002F2D7
	public override string PromptName
	{
		get
		{
			return "PromptRespondToEndRivalryCall";
		}
	}

	// Token: 0x06000A15 RID: 2581 RVA: 0x000310DE File Offset: 0x0002F2DE
	public override IList<TIGameState> GetPossibleTargets(TINationState policyTarget)
	{
		return policyTarget.eligibleEndRivalries.ConvertAll<TIGameState>((TINationState x) => x);
	}

	// Token: 0x06000A16 RID: 2582 RVA: 0x0003110A File Offset: 0x0002F30A
	public override void OnPassage(TINationState enactingNation, TIGameState policyTarget)
	{
		enactingNation.EndRivalry(enactingNation.executiveFaction, policyTarget as TINationState);
	}

	// Token: 0x06000A17 RID: 2583 RVA: 0x0003111E File Offset: 0x0002F31E
	public override float AIAgreeChance(TINationState proposingNation, TIGameState respondingNation)
	{
		return StratPolicyResponseSelector.ChanceEndRivalry(proposingNation, respondingNation.ref_nation);
	}
}
