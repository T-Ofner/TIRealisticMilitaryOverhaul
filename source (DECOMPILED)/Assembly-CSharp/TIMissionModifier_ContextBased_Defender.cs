using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001F7 RID: 503
public class TIMissionModifier_ContextBased_Defender : TIMissionModifier_ContextBased
{
	// Token: 0x060006DC RID: 1756 RVA: 0x00021A08 File Offset: 0x0001FC08
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		if (target.ref_faction != null)
		{
			return TIEffectsState.SumEffectsModifiers(this.context, target.ref_faction, 0f, null);
		}
		return 0f;
	}

	// Token: 0x170000EF RID: 239
	// (get) Token: 0x060006DD RID: 1757 RVA: 0x00021A35 File Offset: 0x0001FC35
	public override string displayName
	{
		get
		{
			return "Effect";
		}
	}
}
