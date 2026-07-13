using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002B3 RID: 691
public class CancelOption : TIPolicyOption
{
	// Token: 0x060009C5 RID: 2501 RVA: 0x000308CB File Offset: 0x0002EACB
	public override PolicyType GetPolicyType()
	{
		return PolicyType.CancelOption;
	}

	// Token: 0x060009C6 RID: 2502 RVA: 0x000308CF File Offset: 0x0002EACF
	public override bool Allowed(TINationState nationState)
	{
		return true;
	}

	// Token: 0x060009C7 RID: 2503 RVA: 0x000308D4 File Offset: 0x0002EAD4
	public override string GetDescription()
	{
		return Loc.T(new StringBuilder(base.dataName).Append(".description").ToString(), new object[]
		{
			TIUtilities.InlineResourceStr(TIFactionState.setPolicyMission.cost.resourceType),
			TIFactionState.setPolicyMission.cost.value
		});
	}

	// Token: 0x060009C8 RID: 2504 RVA: 0x00030934 File Offset: 0x0002EB34
	public override IList<TIGameState> GetPossibleTargets(TINationState policyTarget)
	{
		return null;
	}

	// Token: 0x060009C9 RID: 2505 RVA: 0x00030937 File Offset: 0x0002EB37
	public override void OnPassage(TINationState enactingNation, TIGameState policyTarget)
	{
		TIFactionState executiveFaction = enactingNation.executiveFaction;
		if (executiveFaction == null)
		{
			return;
		}
		executiveFaction.AddToCurrentResource(TIFactionState.setPolicyMission.cost.value, TIFactionState.setPolicyMission.cost.resourceType, false, null);
	}

	// Token: 0x060009CA RID: 2506 RVA: 0x0003096A File Offset: 0x0002EB6A
	public override bool RequiresTargets()
	{
		return false;
	}

	// Token: 0x060009CB RID: 2507 RVA: 0x0003096D File Offset: 0x0002EB6D
	public override int Importance(TINationState policyNation, TIGameState target)
	{
		return -1;
	}
}
