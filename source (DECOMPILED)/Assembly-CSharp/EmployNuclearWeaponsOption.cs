using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002B4 RID: 692
public class EmployNuclearWeaponsOption : TIPolicyOption
{
	// Token: 0x060009CD RID: 2509 RVA: 0x00030978 File Offset: 0x0002EB78
	public override PolicyType GetPolicyType()
	{
		return PolicyType.EmployNuclearWeaponsOption;
	}

	// Token: 0x060009CE RID: 2510 RVA: 0x0003097C File Offset: 0x0002EB7C
	public override bool Allowed(TINationState nationState)
	{
		return nationState.numNuclearWeapons > 0 && this.GetPossibleTargets(nationState).Count > 0;
	}

	// Token: 0x060009CF RID: 2511 RVA: 0x00030998 File Offset: 0x0002EB98
	public override bool HandledAtFactionLevel()
	{
		return true;
	}

	// Token: 0x060009D0 RID: 2512 RVA: 0x0003099B File Offset: 0x0002EB9B
	public override IList<TIGameState> GetPossibleTargets(TINationState policyTarget)
	{
		return policyTarget.NuclearWeaponsTargets(false).ConvertAll<TIGameState>((TIRegionState x) => x.ref_gameState);
	}

	// Token: 0x060009D1 RID: 2513 RVA: 0x000309C8 File Offset: 0x0002EBC8
	public override void OnPassage(TINationState enactingNation, TIGameState policyTarget)
	{
		(policyTarget as TIRegionState).NuclearAttackOnRegion(enactingNation.executiveFaction, enactingNation);
		enactingNation.ChangeNumNuclearWeapons(-1);
	}

	// Token: 0x060009D2 RID: 2514 RVA: 0x000309E3 File Offset: 0x0002EBE3
	public override int Importance(TINationState policyNation, TIGameState target)
	{
		return 2;
	}
}
