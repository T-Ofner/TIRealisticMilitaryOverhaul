using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200020B RID: 523
public class TIMissionModifier_JointCouncilStat : TIMissionModifier_StatBased
{
	// Token: 0x170000F9 RID: 249
	// (get) Token: 0x0600070B RID: 1803 RVA: 0x00022395 File Offset: 0x00020595
	public override string displayName
	{
		get
		{
			return string.Format(Loc.T(base.displayName), TIUtilities.GetAttributeString(this.defenderAttribute));
		}
	}

	// Token: 0x0600070C RID: 1804 RVA: 0x000223B2 File Offset: 0x000205B2
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		return TIMissionModifier.CouncilCollectiveDefense(target.ref_faction, this.defenderAttribute) / 2f;
	}
}
