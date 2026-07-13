using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000064 RID: 100
public class TINationCondition_bOwnsRegion : TINationCondition
{
	// Token: 0x0600027C RID: 636 RVA: 0x00010D8E File Offset: 0x0000EF8E
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x1700003D RID: 61
	// (get) Token: 0x0600027D RID: 637 RVA: 0x00010D96 File Offset: 0x0000EF96
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { GameStateManager.FindByTemplate<TIRegionState>(this.strIdx, false).displayName };
		}
	}

	// Token: 0x0600027E RID: 638 RVA: 0x00010DB8 File Offset: 0x0000EFB8
	public override bool PassesCondition(TIGameState state)
	{
		TIRegionState tiregionState = GameStateManager.FindByTemplate<TIRegionState>(this.strIdx, false);
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.regions.Contains(tiregionState), TIUtilities.GetBoolValue(this.strValue));
	}
}
