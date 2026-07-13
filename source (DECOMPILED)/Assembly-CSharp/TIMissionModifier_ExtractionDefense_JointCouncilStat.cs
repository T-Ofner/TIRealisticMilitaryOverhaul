using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000216 RID: 534
public class TIMissionModifier_ExtractionDefense_JointCouncilStat : TIMissionModifier_StatBased
{
	// Token: 0x170000FD RID: 253
	// (get) Token: 0x06000725 RID: 1829 RVA: 0x000229B4 File Offset: 0x00020BB4
	public override string displayName
	{
		get
		{
			return string.Format(Loc.T(base.displayName), TIUtilities.GetAttributeString(this.defenderAttribute));
		}
	}

	// Token: 0x06000726 RID: 1830 RVA: 0x000229D1 File Offset: 0x00020BD1
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		return TIMissionModifier.CouncilCollectiveDefense(target.ref_councilor.detainingFaction, this.defenderAttribute) / 2f;
	}
}
