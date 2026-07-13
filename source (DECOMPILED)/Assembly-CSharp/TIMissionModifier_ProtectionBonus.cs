using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000213 RID: 531
public class TIMissionModifier_ProtectionBonus : TIMissionModifier_StatBased
{
	// Token: 0x170000FB RID: 251
	// (get) Token: 0x0600071D RID: 1821 RVA: 0x00022771 File Offset: 0x00020971
	public override string displayName
	{
		get
		{
			return string.Format(Loc.T(base.displayName), TIUtilities.GetAttributeString(this.defenderAttribute));
		}
	}

	// Token: 0x0600071E RID: 1822 RVA: 0x00022790 File Offset: 0x00020990
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		if (attackingCouncilor.faction != target.ref_faction)
		{
			if (target.isCouncilorState || (target.isOrgState && target.ref_councilor != null))
			{
				return target.ref_councilor.GetProtectionBonus(this.defenderAttribute);
			}
			if (target.isHabModuleState || target.isHabState)
			{
				return target.ref_hab.GetProtectionBonus(this.defenderAttribute);
			}
			if (target.isRegionState || target.isRegionSpaceFacility || target.isRegionAlienAsset)
			{
				return target.ref_region.GetProtectionBonus(this.defenderAttribute);
			}
		}
		return 0f;
	}
}
