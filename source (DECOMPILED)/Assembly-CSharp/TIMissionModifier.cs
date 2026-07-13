using System;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001EF RID: 495
public abstract class TIMissionModifier : IMissionModifier
{
	// Token: 0x060006C7 RID: 1735
	public abstract float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None);

	// Token: 0x060006C8 RID: 1736 RVA: 0x00021708 File Offset: 0x0001F908
	public static float CouncilCollectiveDefense(TIFactionState councilState, CouncilorAttribute attribute)
	{
		if (councilState == null)
		{
			return 0f;
		}
		return councilState.GetAggregateStat(attribute, false, null);
	}

	// Token: 0x170000EA RID: 234
	// (get) Token: 0x060006C9 RID: 1737 RVA: 0x0002171C File Offset: 0x0001F91C
	public virtual string displayName
	{
		get
		{
			return Loc.T(new StringBuilder(base.GetType().Name).Append(".displayName").ToString());
		}
	}

	// Token: 0x060006CA RID: 1738 RVA: 0x00021742 File Offset: 0x0001F942
	protected static TINationState ObjectToNation(TIFactionState viewingFaction, TIGameState state)
	{
		if (state.isCouncilorState && state.ref_councilor.OnEarth)
		{
			TIGameState tigameState = TIMissionPhaseState.CouncilorLastKnownLocation(viewingFaction, state.ref_councilor);
			return ((tigameState != null) ? tigameState.ref_nation : null) ?? null;
		}
		return state.ref_nation;
	}
}
