using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002AE RID: 686
public class EndAllianceOption : TIPolicyOption
{
	// Token: 0x0600099C RID: 2460 RVA: 0x000303BE File Offset: 0x0002E5BE
	public override PolicyType GetPolicyType()
	{
		return PolicyType.EndAllianceOption;
	}

	// Token: 0x0600099D RID: 2461 RVA: 0x000303C1 File Offset: 0x0002E5C1
	public override bool DegradesRelations()
	{
		return true;
	}

	// Token: 0x0600099E RID: 2462 RVA: 0x000303C4 File Offset: 0x0002E5C4
	public override bool HandledAtFactionLevel()
	{
		return true;
	}

	// Token: 0x17000146 RID: 326
	// (get) Token: 0x0600099F RID: 2463 RVA: 0x000303C7 File Offset: 0x0002E5C7
	public override RelationChange relationChange
	{
		get
		{
			return RelationChange.AllyToNormal;
		}
	}

	// Token: 0x060009A0 RID: 2464 RVA: 0x000303CA File Offset: 0x0002E5CA
	public override bool Allowed(TINationState nationState)
	{
		return this.GetPossibleTargets(nationState).Count > 0;
	}

	// Token: 0x060009A1 RID: 2465 RVA: 0x000303DB File Offset: 0x0002E5DB
	public override IList<TIGameState> GetPossibleTargets(TINationState policyNation)
	{
		return policyNation.eligibleEndAlliances.ConvertAll<TIGameState>((TINationState x) => x.ref_gameState);
	}

	// Token: 0x060009A2 RID: 2466 RVA: 0x00030407 File Offset: 0x0002E607
	public override void OnPassage(TINationState enactingNation, TIGameState policyTarget)
	{
		enactingNation.EndAlliance(enactingNation.executiveFaction, policyTarget as TINationState);
	}
}
