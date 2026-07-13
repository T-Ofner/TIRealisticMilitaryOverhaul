using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200007E RID: 126
public class TIRegionCondition_bAlienNearby : TIRegionCondition
{
	// Token: 0x060002C7 RID: 711 RVA: 0x000114F0 File Offset: 0x0000F6F0
	public override bool PassesCondition(TIGameState state)
	{
		if (state.ref_region != null)
		{
			return TICondition.PassesComparison(this.sign, state.ref_region.ThisAndAdjacentRegions(false).Any<TIRegionState>((TIRegionState x) => x.GetCouncilorsInRegion().Any<TICouncilorState>((TICouncilorState x) => x.isAlien)), TIUtilities.GetBoolValue(this.strValue));
		}
		return false;
	}
}
