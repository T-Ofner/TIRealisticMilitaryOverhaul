using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002B7 RID: 695
public abstract class TIPolicyOptionWithConfirm : TIPolicyOption
{
	// Token: 0x17000149 RID: 329
	// (get) Token: 0x060009E2 RID: 2530
	public abstract string PromptName { get; }

	// Token: 0x060009E3 RID: 2531 RVA: 0x00030B45 File Offset: 0x0002ED45
	public override bool RequiresTargetConfirm()
	{
		return true;
	}

	// Token: 0x060009E4 RID: 2532
	public abstract float AIAgreeChance(TINationState proposingNation, TIGameState respondingState);

	// Token: 0x060009E5 RID: 2533 RVA: 0x00030B48 File Offset: 0x0002ED48
	public virtual float AIAgreeChance_Prospective(TINationState proposingNation, TIGameState respondingState)
	{
		return this.AIAgreeChance(proposingNation, respondingState);
	}

	// Token: 0x060009E6 RID: 2534 RVA: 0x00030B52 File Offset: 0x0002ED52
	public override void OnConfirm(TINationState enactingNation, TIGameState policyTarget)
	{
		this.PromptPolicyResponse(enactingNation, policyTarget);
	}

	// Token: 0x060009E7 RID: 2535 RVA: 0x00030B5C File Offset: 0x0002ED5C
	public virtual void PromptPolicyResponse(TINationState enactingNation, TIGameState policyTarget)
	{
		if (enactingNation.executiveFaction != null && policyTarget.ref_faction == enactingNation.executiveFaction)
		{
			this.EnactPolicy(enactingNation, policyTarget);
			return;
		}
		TIPromptQueueState.AddPromptStatic(policyTarget as TIPolityState, enactingNation, null, this.PromptName, 0);
	}

	// Token: 0x060009E8 RID: 2536 RVA: 0x00030B9C File Offset: 0x0002ED9C
	public override bool Allowed(TINationState nationState)
	{
		return this.GetPossibleTargets(nationState).Count > 0;
	}
}
