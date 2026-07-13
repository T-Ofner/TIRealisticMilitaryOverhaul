using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002B0 RID: 688
public class InitiateRivalryOption : TIPolicyOption
{
	// Token: 0x060009AD RID: 2477 RVA: 0x000306B5 File Offset: 0x0002E8B5
	public override PolicyType GetPolicyType()
	{
		return PolicyType.InitiateRivalryOption;
	}

	// Token: 0x060009AE RID: 2478 RVA: 0x000306B8 File Offset: 0x0002E8B8
	public override bool DegradesRelations()
	{
		return true;
	}

	// Token: 0x060009AF RID: 2479 RVA: 0x000306BB File Offset: 0x0002E8BB
	public override bool HandledAtFactionLevel()
	{
		return true;
	}

	// Token: 0x17000148 RID: 328
	// (get) Token: 0x060009B0 RID: 2480 RVA: 0x000306BE File Offset: 0x0002E8BE
	public override RelationChange relationChange
	{
		get
		{
			return RelationChange.NormalToRival;
		}
	}

	// Token: 0x060009B1 RID: 2481 RVA: 0x000306C1 File Offset: 0x0002E8C1
	public override bool Allowed(TINationState nationState)
	{
		return this.GetPossibleTargets(nationState).Count > 0;
	}

	// Token: 0x060009B2 RID: 2482 RVA: 0x000306D2 File Offset: 0x0002E8D2
	public override IList<TIGameState> GetPossibleTargets(TINationState policyTarget)
	{
		return policyTarget.eligibleRivals.ConvertAll<TIGameState>((TINationState x) => x);
	}

	// Token: 0x060009B3 RID: 2483 RVA: 0x000306FE File Offset: 0x0002E8FE
	public override void OnPassage(TINationState enactingNation, TIGameState policyTarget)
	{
		if (enactingNation.CanRival(policyTarget.ref_nation))
		{
			enactingNation.InitiateRivalry(enactingNation.executiveFaction, policyTarget.ref_nation, false, false);
		}
	}
}
