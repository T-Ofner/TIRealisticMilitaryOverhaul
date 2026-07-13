using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000B1 RID: 177
public class TIFactionCondition_HasControlPointofTypeForMapRegion : TIFactionCondition
{
	// Token: 0x0600035F RID: 863 RVA: 0x000128A8 File Offset: 0x00010AA8
	public override bool PassesCondition(TIGameState state)
	{
		TIRegionState tiregionState = GameStateManager.MapRegionLookup(this.strIdx);
		ControlPointType controlPointType;
		Enum.TryParse<ControlPointType>(this.strValue, out controlPointType);
		TIControlPoint controlPointOfType = tiregionState.nation.GetControlPointOfType(controlPointType);
		return controlPointOfType != null && state.ref_faction != null && TICondition.PassesComparison(this.sign, controlPointOfType.faction == state.ref_faction, true);
	}
}
