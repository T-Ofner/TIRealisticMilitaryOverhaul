using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002B2 RID: 690
public class DeclareIndependenceOption : TIPolicyOption
{
	// Token: 0x060009BC RID: 2492 RVA: 0x00030857 File Offset: 0x0002EA57
	public override bool DegradesRelations()
	{
		return true;
	}

	// Token: 0x060009BD RID: 2493 RVA: 0x0003085A File Offset: 0x0002EA5A
	public override PolicyType GetPolicyType()
	{
		return PolicyType.DeclareIndependenceOption;
	}

	// Token: 0x060009BE RID: 2494 RVA: 0x0003085E File Offset: 0x0002EA5E
	public override bool Allowed(TINationState nationState)
	{
		return nationState.breakaway;
	}

	// Token: 0x060009BF RID: 2495 RVA: 0x00030866 File Offset: 0x0002EA66
	public override bool RequiresTargets()
	{
		return true;
	}

	// Token: 0x060009C0 RID: 2496 RVA: 0x00030869 File Offset: 0x0002EA69
	public override int Importance(TINationState policyNation, TIGameState target)
	{
		return 2;
	}

	// Token: 0x060009C1 RID: 2497 RVA: 0x0003086C File Offset: 0x0002EA6C
	public override IList<TIGameState> GetPossibleTargets(TINationState policyNation)
	{
		return new List<TIGameState> { policyNation.breakawayParent };
	}

	// Token: 0x060009C2 RID: 2498 RVA: 0x0003087F File Offset: 0x0002EA7F
	public override void OnPassage(TINationState enactingNation, TIGameState policyTarget)
	{
		enactingNation.breakawayParent.ReleaseBreakaway(enactingNation.executiveFaction, enactingNation, false);
	}

	// Token: 0x060009C3 RID: 2499 RVA: 0x00030894 File Offset: 0x0002EA94
	public override void EnactPolicy(TINationState enactingNation, TIGameState policyTarget)
	{
		TINotificationQueueState.LogPolicyAdopted(this, enactingNation, enactingNation.breakawayParent, policyTarget, this.Importance(enactingNation, policyTarget), "", "");
		this.OnPassage(enactingNation, enactingNation.breakawayParent);
	}
}
