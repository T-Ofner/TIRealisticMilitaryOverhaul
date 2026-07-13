using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002B5 RID: 693
public class DisarmNuclearWeaponsOption : TIPolicyOption
{
	// Token: 0x060009D4 RID: 2516 RVA: 0x000309EE File Offset: 0x0002EBEE
	public override PolicyType GetPolicyType()
	{
		return PolicyType.DisarmNuclearWeaponsOption;
	}

	// Token: 0x060009D5 RID: 2517 RVA: 0x000309F2 File Offset: 0x0002EBF2
	public override bool WeakensNation()
	{
		return true;
	}

	// Token: 0x060009D6 RID: 2518 RVA: 0x000309F5 File Offset: 0x0002EBF5
	public override bool Allowed(TINationState nationState)
	{
		return nationState.numNuclearWeapons > 0 && nationState.ExecutivePowerConsolidated;
	}

	// Token: 0x060009D7 RID: 2519 RVA: 0x00030A08 File Offset: 0x0002EC08
	public override IList<TIGameState> GetPossibleTargets(TINationState policyTarget)
	{
		return new List<TIGameState> { policyTarget };
	}

	// Token: 0x060009D8 RID: 2520 RVA: 0x00030A16 File Offset: 0x0002EC16
	public override bool RequiresTargets()
	{
		return false;
	}

	// Token: 0x060009D9 RID: 2521 RVA: 0x00030A19 File Offset: 0x0002EC19
	public override void OnPassage(TINationState enactingNation, TIGameState policyTarget)
	{
		enactingNation.ChangeNumNuclearWeapons(-5);
		if (enactingNation.numNuclearWeapons == 0)
		{
			enactingNation.SetAccumulatedInvestmentPoints(PriorityType.Military_BuildNuclearWeapons, 0f, true);
		}
	}
}
